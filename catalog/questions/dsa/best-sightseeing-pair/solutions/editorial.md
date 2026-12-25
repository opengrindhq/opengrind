## Try every pair

Two tall spots make a good pair, but every step between them costs a point. So the two tallest spots may lose to a pair standing closer together.

The sure way is to score every pair. Take each spot `i` as the earlier one, and every spot `j` after it as the later one. The score is `values[i] + values[j] - (j - i)`. Keep the highest.

The picture below does this on the third example. The grid has a cell for every pair: row is the earlier spot, column the later one. Each step fills one row.

<figure data-figure="every-pair"></figure>

No pair is skipped, so it is correct. But 50,000 spots make about 1.25 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Carry the best earlier spot along the route

Turn the question around. Fix the later spot, and ask which earlier spot is its best partner. An earlier spot adds its rating, minus the steps walked since.

Every earlier spot loses one point at each step, all of them together. So their order never changes: a spot that is ahead now stays ahead for the rest of the route. The picture below shows two of them.

<figure data-figure="falling-together"></figure>

So we only need to remember one earlier spot. To compare two, carry their numbers back to position 0. There, spot `i` stands at `values[i] + i`, its rating plus its position. The larger number is the better partner for every later spot.

The code keeps that number in `best_left`. At spot `j`, it adds `best_left - j` to the pair. This is the same score, split into a part for each spot: `(values[i] + i) + (values[j] - j)`.

The first two spots make the first pair, and the better of them is carried on. Then each spot does two things, in this order:

1. Score it with the carried spot, and keep the highest score.
2. Compare it with the carried spot, and carry the better one.

The picture below runs this on the third example. Watch the orange box, which is what the carried spot still adds. When the rating above it is larger, the new spot takes over. Brute force scored all fifteen pairs. Here only five are scored.

<figure data-figure="one-walk"></figure>

This pattern is called a running maximum: one pass, keeping the largest value seen.

### Why nothing is missed

A spot is dropped only when another earlier spot adds at least as much to every later pair. So the best partner for each later spot is always the one carried, and every later spot gets scored with it.

The order of the two steps matters. Comparing first would let a spot pair with itself. On `[3, 1, 2]` that mistake returns 4, but the answer is 3.

It also isn't enough to carry the tallest rating. On `[10, 9, 1, 1, 1, 1, 1, 1, 1, 10]` the two tallest spots score only 11, because they are nine steps apart. The first two spots score 18.

### Cost

Each spot takes constant work, so this is O(n) time. Two numbers are kept, so it is O(1) space.
