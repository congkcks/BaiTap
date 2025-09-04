using Microsoft.AspNetCore.Mvc;

namespace BaiTap.ViewComponents;

public class HotProductViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var hotProducts = new List<string>
        {
            "Nồi cơm điện Zojirushi NP-HRQ10",
            "Nồi cơm điện Tiger JAX-T18U",
            "Nồi cơm điện Cuckoo CRP-P1009",
            "Nồi cơm điện Supor CFXB40FC"
        };

        return View(hotProducts);
    }
}
