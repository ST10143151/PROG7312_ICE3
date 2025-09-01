using GameScriptManager.Web.Services;
using GameScriptManager.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GameScriptManager.Web.Controllers;

public class ScriptController : Controller
{
    private readonly ScriptBuilder _builder;

    public ScriptController(ScriptBuilder builder)
    {
        _builder = builder;
    }

    [HttpGet("/script")]
    public IActionResult Index()
    {
        var list = _builder.BuildAndSort();
        var vm = new FullScriptViewModel
        {
            Combined = list.ToJoinedString("\n\n", includeNumbers: true),
            OrderedNodes = list.ToList()
        };
        return View(vm);
    }

    [HttpGet("/script/line")]
    public IActionResult Line(int i = 0)
    {
        var list = _builder.BuildAndSort();
        var nodes = list.ToList();
        var count = nodes.Count;
        var index = _builder.ClampIndex(i, count);
        var vm = new LineViewModel
        {
            Index = index,
            Count = count,
            Current = count > 0 ? nodes[index] : null
        };
        return View(vm);
    }
}

