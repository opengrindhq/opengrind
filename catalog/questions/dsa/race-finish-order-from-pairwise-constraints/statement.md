Racers are numbered 0 to n - 1. You are given the number of racers `n` and a list of pairs `[a, b]`, each meaning racer `a` finishes before racer `b`. Pairs may repeat, and a pair may name the same racer twice.

Return a list of three integers `[status, first, last]`:
- `status` is 0 if the pairs contradict each other, so no finishing order fits.
- `status` is 1 if exactly one finishing order fits. Then `first` is the racer in first place and `last` is the racer in last place.
- `status` is 2 if more than one finishing order fits.

When `status` is 0 or 2, `first` and `last` are both -1.

## Constraints

- `1 <= n <= 100000`
- `0 <= len(pairs) <= 150000`
- `0 <= a < n` and `0 <= b < n` for every pair `[a, b]`
