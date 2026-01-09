using NewYeaResolutionsApi.Models;
namespace NewYeaResolutionsApi.Services;

public class ResolutionStore
{
    public static List<Resolution> Resolutions = new();
    public static int NextId = 1;
}
