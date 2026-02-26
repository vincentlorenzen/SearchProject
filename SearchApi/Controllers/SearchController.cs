using Microsoft.AspNetCore.Mvc;
using SearchApi.Model;
using Shared.Model;

namespace SearchApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private static readonly SearchLogic _logic = new SearchLogic(new DatabaseSqlite());

    [HttpPost]
    public ActionResult<SearchResult> Search([FromBody] SearchRequest req)
    {
        req.Query ??= Array.Empty<string>();

        var result = _logic.Search(req.Query, req.MaxAmount, req.CaseSensitive);
        return Ok(result);
    }
}