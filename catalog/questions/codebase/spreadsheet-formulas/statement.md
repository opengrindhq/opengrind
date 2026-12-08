You've just joined the team that owns a small spreadsheet engine. People type numbers and formulas into cells, and the engine shows what each cell works out to.

Users have reported wrong answers. Product also wants the engine to stop working out every cell on every change, and big sheets make it fall over.

The tests call the `Sheet` class in `{{path:sheet}}`:

- `Sheet()` makes an empty sheet.
- `{{sig:set}}` types text into a cell, for example `{{sig:set}}`. A formula starts with `=`. An empty text clears the cell.
- `{{sig:get}}` returns what the cell shows, such as `"14"`, `"3.5"`, `"#DIV/0!"`, or `""` for an empty cell.

Formulas use `+ - * /`, brackets, a leading minus, and `SUM`, `MIN` and `MAX` over cells, numbers and ranges such as `A1:B3`. An empty cell counts as 0, except inside a range, where empty cells are left out: `MIN(A1:A3)` with A2 empty is the smaller of A1 and A3. Whole numbers show without a point; others show to at most six places.

Run the tests to see where things stand.
