using Asp.Versioning;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using para.Controllers.Api;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace para.Swagger;

internal static class SwaggerVersionConflicts
{
    internal static ApiDescription Resolve(IEnumerable<ApiDescription> descriptions)
    {
        var candidates = descriptions.ToArray();
        if (candidates.Length == 2)
        {
            var v1 = candidates.FirstOrDefault(api => api.GetApiVersion() == new ApiVersion(1, 0));
            var v2 = candidates.FirstOrDefault(api => api.GetApiVersion() == new ApiVersion(2, 0));
            if (v1 != null && v2 != null &&
                (v1.ActionDescriptor.Id == v2.ActionDescriptor.Id || IsProductList(v1, v2)))
                return v1;
        }

        throw new SwaggerGeneratorException("Конфликт HTTP-метода и маршрута Swagger: " +
            string.Join(", ", candidates.Select(api => $"{api.HttpMethod} {api.RelativePath} ({api.ActionDescriptor.DisplayName})")));
    }

    private static bool IsProductList(ApiDescription v1, ApiDescription v2) =>
        IsProductListAction(v1, nameof(ProductsController.GetAll))
        && IsProductListAction(v2, nameof(ProductsController.GetAllV2));

    private static bool IsProductListAction(ApiDescription api, string actionName) =>
        api.HttpMethod == HttpMethods.Get && api.RelativePath == "api/products"
        && api.ActionDescriptor is ControllerActionDescriptor action
        && action.ControllerTypeInfo.AsType() == typeof(ProductsController)
        && action.MethodInfo.Name == actionName;
}
