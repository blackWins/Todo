using Todo.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Todo.Permissions;

public class TodoPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TodoPermissions.GroupName);


        var booksPermission = myGroup.AddPermission(TodoPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(TodoPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(TodoPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(TodoPermissions.Books.Delete, L("Permission:Books.Delete"));
        
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TodoPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TodoResource>(name);
    }
}
