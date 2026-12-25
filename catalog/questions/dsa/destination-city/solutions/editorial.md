## Search every path for each ending city

The paths come in any order, so the last one listed may not be the last one travelled. We need a sign that marks the end of the trip wherever its path sits in the list.

That sign is in the question: no path leaves the destination. Every other city on the trip has a path out of it, so it appears as the start of some path.

The simplest way is to test each ending city. Read the starting cities one by one. If one matches, the trip goes on, so try the next ending city. If none matches, this is the destination.

The picture below runs this on the last example. In the grid, a row is an ending city and a column is a starting city. Watch how many cells it takes to settle one row.

<figure data-figure="search-each"></figure>

It is correct, because a city is returned only after every start has been read. But each ending city begins the same reading again. For `n` paths that is up to `n × n` comparisons, so O(n²) time and O(1) space. At 100 paths this passes, but the repeated reading is easy to avoid.

## Collect the starting cities, then check each ending city

The starting cities never change, so read them once and remember them. Then each ending city needs one question: is it among the starts?

Make two passes over the paths:

1. Put every starting city in a set.
2. Look up each ending city in the set. Return the first one that is missing.

The picture below runs both passes on the same paths. In the first four steps, watch the trip turn blue: a blue city has a path leaving it. Only one city stays plain. The later steps find that city from the list, with one lookup for each end.

<figure data-figure="collect"></figure>

A set that finds a name directly, without reading through all the others, is called a hash set.

### Why it is correct

The trip has at least one path, so some path arrives at the destination. The second pass must therefore meet it as an ending city. Every other city has a path leaving it, so it is in the set and gets skipped. The first missing city can only be the destination.

The set must be complete before the first lookup. Suppose you check each path's end while still collecting. On `[["Ana", "Bob"], ["Bob", "Cy"], ["Cy", "Dee"]]`, the first check finds no Bob in the set and returns `"Bob"`. The path leaving Bob simply hadn't been read yet. The answer is `"Dee"`.

Compare the names exactly as given. On `[["Rome", "Paris"], ["Paris", "paris"]]` the trip ends in `"paris"`. Lowercasing the names would merge two different cities, and no ending city would be missing from the set.

### Cost

The first pass adds `n` names and the second makes at most `n` lookups. Names have at most 10 letters, so each takes constant time on average. That is O(n) time. The set holds one name for each path, so it takes O(n) space.
