using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using para.Controllers.Api;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace para.Swagger;

public sealed class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.ActionDescriptor is not ControllerActionDescriptor action ||
            action.ControllerTypeInfo.AsType() != typeof(ProductsController))
            return;

        operation.Parameters ??= [];
        var parameter = operation.Parameters.SingleOrDefault(p => p.Name == "api-version" && p.In == ParameterLocation.Query);
        if (parameter == null)
        {
            parameter = new OpenApiParameter { Name = "api-version", In = ParameterLocation.Query };
            operation.Parameters.Add(parameter);
        }

        parameter.Required = true;
        parameter.Description = "Версия REST API.";
        parameter.Schema = new OpenApiSchema
        {
            Type = "string",
            Default = new OpenApiString("1.0"),
            Enum = [new OpenApiString("1.0"), new OpenApiString("2.0")]
        };

        if (context.MethodInfo.Name == nameof(ProductsController.GetAll))
        {
            operation.Description = "Схема ответа в Swagger соответствует версии 1.0, которая возвращает массив товаров. " +
                "Версия 2.0 возвращает объект с полями items, total, page и pageSize. " +
                "У каждого элемента items есть вложенные блоки product, pricing и availability.";
        }
    }
}
