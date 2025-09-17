using Volo.Abp.Application.Services;
using Todo.Localization;

namespace Todo.Services;

/* Inherit your application services from this class. */
public abstract class TodoAppService : ApplicationService
{
    protected TodoAppService()
    {
        LocalizationResource = typeof(TodoResource);
    }
}