## Check every start and end

Long subarrays are not always worse. A middle with a negative sum raises the value, so the best start and end may stand far apart.

The sure way is to try them all. Fix a start, then move the end right one element at a time. Each time, the old end joins the middle, so the middle sum grows by one addition.

The picture below does this on the fourth example. The grid has a cell for every subarray: row is the start, column the end. Each step fills one row.

<figure data-figure="every-pair"></figure>

Nothing is skipped, so it is correct. But 100,000 elements make about 5 billion subarrays. That is O(n²) time and O(1) space, which is too slow.

## Prefix sums with a running best start

Turn the question around. Fix the end, and ask which start is its best partner. A start adds its own element, minus the middle.

Now move the end one to the right. The old end joins the middle of every subarray that started before it. So each of those starts changes by the same amount, and their order stays as it was. The picture below follows two starts.

<figure data-figure="same-change"></figure>

So we only need to carry one start. To compare two, we need a number that doesn't change as the end moves.

Keep the sum of everything before each position, called a prefix sum: `prefix[j]` adds up `nums[0]` to `nums[j - 1]`. The middle from `i` to `j` is then `prefix[j] - prefix[i + 1]`, one subtraction. Put that into the value and split it:

`(nums[i] + prefix[i + 1]) + (nums[j] - prefix[j])`

The first bracket belongs to the start alone. We call it the start value. The largest one is the best partner for every later end, and the code keeps it in `best_start`.

Each end then does two things, in this order:

1. Score it, alone and with the carried start, and keep the largest value.
2. Work out its own start value, and carry the larger one.

The picture below runs this on the fourth example. Watch the orange box, which is what the carried start adds at this end. When a start loses its place, the rest of its row is crossed out. Brute force scored all 28 subarrays. Here only 13 are scored.

<figure data-figure="one-walk"></figure>

### Why nothing is missed

A start is dropped only when another start adds at least as much at every later end. So the best partner for each end is always the one carried. Every end is scored with it, and alone.

Scoring alone matters. On `[-9, -4, -7]` every longer subarray is worse than its best single element. Code that skips single elements returns -11, but the answer is -4.

The order matters too. Comparing first would let an element be both start and end. On `[2, 9]` that mistake returns 27, but the answer is 11.

### Cost

The prefix sums take one pass and the ends another, with constant work at each element. That is O(n) time. The prefix sums are stored, so it is O(n) space. Each end reads only its own prefix sum, so a single running total would bring that down to O(1).
