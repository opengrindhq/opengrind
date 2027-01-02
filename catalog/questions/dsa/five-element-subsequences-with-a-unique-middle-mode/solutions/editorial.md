## Check every choice of five positions

Whether five picks count depends on all five together. So the simplest way is to form every choice and count its values.

Count how often the middle value appears. Then find the highest count among the other values, its closest rival. The choice counts only when the middle value is ahead. A tie fails.

The picture below checks all six choices in the second example. Watch the second step: 3 and 1 both appear twice, so nobody wins.

<figure data-figure="every-choice"></figure>

This is correct, because no choice is skipped. But 1,000 numbers make about 8 trillion choices of five. That is O(n⁵) time and O(1) space, which is far too slow. We need to count many choices at once without forming them.

## Fix the middle pick and count by its copies

Every choice has exactly one middle position. So fix the middle, count the choices that win with it, and add up over all positions. Two picks then come from its left and two from its right.

What decides a win? Only how many of the five picks equal the middle value, and what the rest do. The picture below sorts some choices by that number.

<figure data-figure="copies"></figure>

So there are three groups:

- **One copy never wins.** Every other value picked appears at least once too.
- **Three or more copies always win.** At most two picks are left, and two can't catch three.
- **Two copies win only when the other three picks all differ.** Two equal ones would tie.

### Three or more copies

Here the other picks can be anything, so multiply. Write `pairs(k) = k × (k - 1) / 2` for the ways to pick two of `k` things. For each side, count the copies of the middle value and the other numbers.

To get three copies with one extra on each side, take `same_left × other_left × same_right × other_right`. Both extras may also come from one side. Four and five copies work the same way.

### Exactly two copies

Say the second copy comes from the left. The left also gives one other value, `v`. The right gives two picks, and neither may be the middle value or `v`. They must also differ from each other.

Counting pairs that differ is hard directly. Counting all pairs and taking away the equal ones is easy. The picture below does this for the 5 at position 2 in the fourth example, with `v = 1`.

<figure data-figure="two-copies"></figure>

Without 1s, three numbers are left on the right, so `pairs(3) = 3` pairs. One of them is two 3s. That leaves 2. Counting everything, then taking away what isn't allowed, is called complementary counting.

Do this for every `v`, and multiply by how many copies of `v` the left has. Then swap the sides, for a second copy from the right.

### The whole count

The picture below gives every position in the fourth example a turn. Watch the two sides' counts, then the wins they make.

<figure data-figure="each-middle"></figure>

The wins are 6, 0, 2 and 2 for the four positions that can be a middle. The answer is 10.

### Why nothing is missed

Each choice has one middle, and one number of copies of its value. So it falls in exactly one group of one middle. Each group is counted in full, less only the choices where another value ties or beats the middle one.

The easy mistake is to check `v` and forget the equal pair. On `tie-trap`, `[1, 2, 2, 3, 3]`, that returns 1. The two 3s tie with the two 2s, so the answer is 0.

### Cost

For each of the `n` middles, we go over the different values once, keeping a sum for each side. There are at most `n` of them, so this is O(n²) time. The counts for each value take O(n) space.

The total can pass 8 trillion before the modulo. Keep it in a 64-bit integer.
