Build a class that keeps a set of integer intervals and reports how many distinct integers the set covers.

The class has three parts:

- A constructor that starts with no intervals.
- `add(left, right)`, which adds every integer from `left` to `right`, both included, to the set.
- `count()`, which returns how many integers appear in at least one interval added so far.

An integer that sits in several intervals is counted once.

## Constraints

- `1 <= left <= right <= 10^9` for every call to `add`.
- At most `10^5` calls to `add` and `count` in total.
- At least one call to `count` is made.
