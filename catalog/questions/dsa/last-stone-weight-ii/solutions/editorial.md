## Try every split

You choose every smash, and an early choice changes every later one. There are far too many orders to try. So ask what any order does in the end.

A smash takes the lighter weight away from the heavier one. Follow one stone through all the smashes: its weight ends up either added or taken away. So the last stone always weighs one pile of stones minus another pile. It is the gap between two piles.

It also works the other way round. Share the stones between two piles, then only smash across, one stone from each. Both piles lose the same weight, so the gap never changes. The picture below does this with the first example.

<figure data-figure="smashes"></figure>

Usually one pile runs out first and the other still holds a few stones. When the gap is the smallest possible, that can't happen with two or more left. Smashing two of those would leave less than the gap, and no order can do that. So one stone is left, or none if the gap is 0, and it weighs exactly the gap.

The smashing is gone from the question. We need the split with the smallest gap.

The simplest way is to try them all. Each stone is in the pile or not, and the other pile gets the rest. The picture below tries all 8 splits of the second example.

<figure data-figure="every-split"></figure>

With `n` stones there are 2ⁿ splits, and adding up a pile takes up to `n` steps. That is O(2ⁿ · n) time and O(1) space. For 30 stones it is over a billion splits, which is too slow.

## Table of reachable pile weights

Many different piles weigh the same, and the gap depends only on the weight. So keep the weights, not the piles. The total is at most 30 × 100 = 3,000, so there are few weights to keep.

Take the stones one at a time. A new stone can stay out of the pile, so every weight we had is still there. Or it can go in, so every weight we had also appears with the stone added.

The picture below does this for `[2, 5, 3, 2]`, with one row for each stone. Watch the third stone, 3. One of the orange weights above it moves onto a weight that is already marked.

<figure data-figure="weights"></figure>

### Read the answer

The last row holds every weight a pile can have. If one pile weighs `s`, the other weighs `total - s`, and the gap is `total - 2 × s`. So we want the lighter pile as heavy as it can be. It is never above half the total. The picture below looks for the largest mark up to there.

<figure data-figure="closest"></figure>

This is dynamic programming, and this shape of it is called subset sum, or 0/1 knapsack: each stone is used once or not at all.

### One row is enough

Each row only reads the row above it, so we can keep one row, `reachable`, and update it in place. Weight `s` gets a mark when `s - weight` has one.

Now the order matters. The picture below uses two stones, `[1, 3]`, and visits the weights from the total down.

<figure data-figure="downward"></figure>

Each step reads a lighter weight, which this stone hasn't touched yet. Going from light to heavy breaks that. The next picture runs it on the same stones.

<figure data-figure="upward"></figure>

The single 1 is counted again and again. The code returns 0, but the answer is 2.

### Why not always smash the two heaviest?

That is the rule of a simpler version of this game, and here it can miss. On `[2, 2, 2, 3, 3]` the two 3s vanish, then two 2s, and a 2 is left. But 2 + 2 + 2 and 3 + 3 both weigh 6, so the best gap is 0.

### Cost

Let S be the total weight. Each of the `n` stones visits at most S weights, so the time is O(n · S). That is at most 30 × 3,000, or 90,000 steps. One row of S + 1 marks is O(S) space.
