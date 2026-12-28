Build a class that stores intervals of integers and reports how many different integers they cover.

- `CountIntervals()` starts with no intervals.
- `add(left, right)` adds every integer from `left` to `right`, both included.
- `count()` returns how many integers lie in at least one interval added so far. It returns 0 before the first `add`.

An integer that lies in several intervals counts once. The same interval can be added more than once.

<figure data-figure="question"></figure>

## Constraints

- `1 <= left <= right <= 10^9` for every call to `add`.
- At most `10^5` calls to `add` and `count` in total.
- At least one call to `count` is made.
