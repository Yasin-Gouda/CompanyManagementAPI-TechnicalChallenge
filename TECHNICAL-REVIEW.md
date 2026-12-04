# Technical review and demonstration

1. **FromRoute vs FromQuery:** FromRoute gets values embedded in a matched route, e.g. id. FromQuery gets values after `?`, e.g. minSalary. Route values identify a resource; query values filter or modify the view.
2. **Multiple GET actions:** Yes. Attribute routing matches HTTP method and path/template constraints. Literal segments are more specific than parameter segments. Each action should have an unambiguous route.
3. **`{id:int}` vs `{id}`:** int requires an integer route value; a mismatch fails route selection and returns 404 when no other route matches. Unconstrained `{id}` can match text and subsequent binding may fail with 400.
4. **Ambiguity:** Multiple endpoints with the same HTTP method and equally preferred matching templates/constraints cause an ambiguous match. Use distinct literals or genuinely disjoint constraints.
5. **IActionResult vs ActionResult<T>:** IActionResult is flexible for multiple response types/statuses. ActionResult<T> describes a typed successful response while permitting status results. This project uses IActionResult for consistent conditional responses.
6. **FK and navigation:** DepartmentId enforces relational integrity; Department and Employees navigation properties allow EF to traverse and load relationships.
7. **Include vs Select:** Include loads related entities for materialization; Select projects specific fields/DTOs and can translate related fields to joins/subqueries. This project demonstrates both.
8. **Async EF:** It avoids blocking request threads while waiting on database I/O, improving server scalability. Await operations sequentially on the same DbContext; do not run parallel operations on it.

## Demonstration

Run the Postman collection against localhost:5182. Show department creation and Location header, create two employees, nested department/employee lookup, wrong-department 404, optional search with and without a name, invalid alpha/decimal route 404, filter and pagination/sorting, 400 validation, 409 occupied-department deletion, updates and successful cleanup. Show the generated test report and migrations in Visual Studio.
