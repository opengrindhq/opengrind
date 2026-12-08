You are given `paths`, a list of one-way trips. Each trip is a pair `[from, to]`, meaning there is a direct path from city `from` to city `to`.

The paths form one line with no loops. Start in some city and follow the paths, and you pass through every city in order. Exactly one city is the end of the line: it has no path leaving it.

City names are compared exactly: `Paris` and `paris` are different cities, and so are `Rome` and `Rome ` (a space counts as part of the name).

Return that destination city.

## Constraints

- `1 <= paths.length <= 100`
- `paths[i].length == 2`
- `1 <= length of each city name <= 10`
- City names use only upper and lower case English letters and the space character.
- In each path, the two cities are different.
