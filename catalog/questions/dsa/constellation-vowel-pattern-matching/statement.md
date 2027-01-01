You get a grid with 3 rows and `N` columns. Each cell is `*` (a star), `.` (empty space) or `#` (a divider).

Five vowels can be drawn in the grid. Each one is a 3x3 block of stars and empty cells:

- A: `.*.` / `***` / `*.*`
- E: `***` / `**.` / `***`
- I: `***` / `.*.` / `***`
- O: `***` / `*.*` / `***`
- U: `*.*` / `*.*` / `***`

Every column is either entirely `#`, or part of a vowel block. The other columns form galaxies: a galaxy is a run of columns with no divider, made of vowel blocks placed side by side. Two galaxies are always separated by one or more all-`#` columns.

<figure data-figure="question"></figure>

Return one string. Read the vowels from left to right and write their letters. Put one `#` between two galaxies wherever one or more divider columns separate them. Leading and trailing dividers add nothing. If the grid has no vowels, return an empty string.

## Constraints
- `1 <= N <= 100000`, where `N` is the number of columns; the grid has exactly 3 rows of `N` cells
- Every cell is `*`, `.` or `#`
- The grid is always valid as described above
