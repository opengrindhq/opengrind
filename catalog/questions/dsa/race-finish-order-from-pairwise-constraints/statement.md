There are `n` racers, numbered 0 to `n - 1`. They finish one after another, with no ties.

You are given a list of pairs. Each pair `[a, b]` says that racer `a` finishes before racer `b`.

<figure data-figure="question"></figure>

Return a list of three integers `[status, first, last]`:

- `status` is 0 if the pairs contradict each other, so no finishing order fits.
- `status` is 1 if exactly one finishing order fits. Then `first` is the racer in first place and `last` is the racer in last place.
- `status` is 2 if more than one finishing order fits.

When `status` is 0 or 2, `first` and `last` are both -1.

## Constraints

- `1 <= n <= 100000`
- `0 <= len(pairs) <= 150000`
- each pair is `[a, b]` with `0 <= a < n` and `0 <= b < n`
- pairs may repeat
- `a` may equal `b`, and then no order fits
