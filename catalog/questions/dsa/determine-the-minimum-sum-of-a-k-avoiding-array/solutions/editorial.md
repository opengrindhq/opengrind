## Walk up and skip clashes

We want the smallest sum, so small numbers are best. But some small numbers can't be together. With `k = 6`, the numbers 1 and 5 clash, because 1 + 5 = 6.

Each number `x` can clash with only one other number: `k - x`. Call that its **partner**. A set can hold only one of two partners, so we want the smaller.

Walking up from 1 does this for us, because it always meets the smaller partner first. Take each number unless its partner is already taken. A set, which answers "is this number taken?" at once, keeps track.

The picture below walks `n = 5`, `k = 6`. Watch the crosses: taking a small number rules out its partner further along.

<figure data-figure="walk"></figure>

Two kinds of number never clash at all:

- **Exactly half of `k`.** Its partner is itself, and the set holds only one of it.
- **`k` and everything above.** The partner would be 0 or less, which isn't a positive number.

### Why no set is smaller

Take any valid set. Wherever it holds the larger of two partners, swap in the smaller one. The smaller one wasn't there, so the swap is allowed, and the sum goes down. Now the set uses only numbers that the walk would take. The walk takes the first `n` of those, so its sum is the smallest.

### Cost

The walk takes `n` numbers and skips fewer than `k / 2`. That is O(n + k) time. The set of taken numbers uses O(n) space.

## Take the small values, then continue from k

Look at the last step of the walk. The numbers taken are 1, 2, 3 and then 6, 7. They always form at most two unbroken runs, and `k` alone decides where:

- **From 1 up to half of `k`,** rounded down. Two different numbers in this run add up to less than `k`.
- **From `k` up.** Nothing here has a positive partner.

Every number in between is the larger of two partners, so it is ruled out.

So there is nothing to visit. Take `small = min(n, k // 2)` numbers from the first run. The other `rest = n - small` come from the second run.

A run of consecutive numbers has a quick sum: (first + last) × how many ÷ 2. This works because the average of the run is halfway between its first and last number.

The picture below does this for the same input, one run at a time.

<figure data-figure="two-runs"></figure>

When `n` is at most half of `k`, the first run is enough. Then `rest` is 0, and the second sum is 0 too. That happens for `n = 1`, `k = 50`, where the answer is 1.

### Traps

**Skipping half of `k`.** It looks as if 3 clashes when `k = 6`, because 3 + 3 = 6. But the rule is about two different numbers. The picture below shows what the mistake costs.

<figure data-figure="half-skipped"></figure>

**Skipping `k` itself.** The number `k` would need 0 to make a clash, and 0 isn't positive. With `n = 3`, `k = 2`, the answer is 1 + 2 + 3 = 6. Starting the second run at `k + 1` gives 1 + 3 + 4 = 8.

### Cost

A few sums, however large `n` and `k` are: O(1) time and O(1) space.
