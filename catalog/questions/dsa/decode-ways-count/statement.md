You are given a string `s` made only of the digits 1 to 9. Count its command units. There are two kinds:

- Every single digit is one unit.
- Every two digits next to each other are one unit if the number they make is at most 26.

<figure data-figure="question"></figure>

Units may overlap, so one digit can be part of several. Units at different positions count separately, even when they look the same. You are counting the units, not the ways to split the string into them.

Return the total number of units.

## Constraints

- `1 <= len(s) <= 10^5`
- Every character of `s` is a digit from `1` to `9`.
