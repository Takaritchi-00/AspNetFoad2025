namespace WebAPIFoad2025.Helpers
{
    using AutoMapper;
    using WebAPIFoad2025.Models.UsersColis;
    using WebAPIFoad2025.Entities;
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            // CreateRequest -> User
            CreateMap<CreateRequest, UsersColis>();

            CreateMap<UpdateRequest, UsersColis>()
.ForAllMembers(x => x.Condition(
(src, dest, prop) =>
{
    // ignore both null & empty string properties
    if (prop == null) return false;
    if (prop.GetType() == typeof(string) && string.IsNullOrEmpty((string)prop)) return false;
    return true;
}
));

        }
    }
}
