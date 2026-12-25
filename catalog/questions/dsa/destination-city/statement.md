You are given `paths`, a list of one-way paths between cities. Each path is a pair `[from, to]`: it goes directly from city `from` to city `to`.

Together, the paths form one trip that visits every city once, with no loops. The list may give the paths in any order.

Return the destination: the one city with no path leaving it.

<figure data-figure="question"></figure>

City names are compared exactly. `Paris` and `paris` are different cities, and so are `Rome` and `Rome ` with a space at the end.

## Constraints

- `1 <= paths.length <= 100`
- `paths[i].length == 2`
- `1 <= length of each city name <= 10`
- City names use only upper and lower case English letters and spaces.
- The two cities in a path are different.
