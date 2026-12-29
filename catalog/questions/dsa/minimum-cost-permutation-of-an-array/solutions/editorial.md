## Try every order

The cheapest step now can force expensive steps later. On the first example, taking the cheapest step each time builds the loop 0, 2, 3, 1. Its first two steps are free, but it costs 4 in all. The loop 0, 1, 2, 3 costs only 2.

So start with what can't go wrong: price every order and keep the cheapest. Go through the orders from smallest to largest, and replace the best only when a cost is strictly lower. Then the first of several equal orders is the one we keep.

The picture below does this for three values. Watch what happens from the third order on.

<figure data-figure="every-order"></figure>

It is correct, because every loop is among these orders. But there are `n!` orders with `n` steps each. That is O(n! × n) time and O(n) space. For 14 values that is about 87 billion orders.

## Table over used values and the last value placed

The picture shows one saving: a loop costs the same wherever it starts. The lexicographically smallest way to write any loop starts with 0. So fix 0 as the start.

That still leaves `(n - 1)!` orders. The larger saving comes from asking what the rest of a loop depends on. **Once we know which values are placed and which one is last, the cheapest way to finish is settled.** The order of the earlier values changes only what we have already paid.

So keep one number for each pair: the set of placed values, and the value placed last. The number is the cheapest cost to place everything else and step home to 0.

To work out a box, try each value still to place. Add the cost of the step there to the box it leads to, and keep the smallest sum. That box has one more value placed, so fill the sets from the full one down to `{0}`.

The picture below does this for the first example. The small grid holds the cost of each step, `|a - nums[b]|` for row `a` and column `b`. Each step of the picture fills one row from boxes further up.

<figure data-figure="cheapest-finish"></figure>

The last box says the cheapest loop costs 2. The answer is the loop itself, so walk through the boxes from the start. At each value, move to one whose step cost plus box equals the box we stand on. When several do, take the smallest.

<figure data-figure="read-order"></figure>

### A set as a number

The code stores a set as a number called a bitmask: bit `k` is 1 when `k` is placed. The set {0, 1, 3} is `1011` in binary, which is 11. The bit for 0 is on the right.

- `(placed >> k) & 1` asks whether `k` is placed.
- `placed | (1 << k)` places `k`.

Every set holds 0, so the code goes through odd numbers only. The code also fills boxes with 0 last in larger sets. No loop uses them, so the picture shows dots there.

### Why it's correct

Placing a value makes the set's number larger. The code goes from large to small, so every box it reads is already final. Each box tries every next value, so it can't miss the cheapest finish.

The walk moves only where the cheapest cost stays reachable, so it ends on a cheapest loop. It takes the smallest such value at every position. That is exactly the lexicographically smallest answer.

Solving each state once and building on it is dynamic programming. Over sets like these, it is called bitmask DP.

### Traps

- **Always taking the cheapest next step.** On `greedy-trap-six` it builds 0, 3, 4, 1, 2, 5, which costs 6. The answer costs 2.
- **Leaving out the step home.** If the full set's boxes start at 0, `tie-greedy-trap` returns 0, 2, 1. The answer is 0, 1, 2.
- **Taking any value that keeps the cost.** Trying the largest first returns 0, 2, 1, 3 on `example-1`. It costs 2 as well, but 0, 1, 2, 3 comes first.

### Cost

There are `2^n` sets and `n` values to stand on. Each box tries up to `n` next values. That is O(2^n × n²) time and O(2^n × n) space. The walk adds only O(n²). For 14 values that is at most about 3 million steps.
