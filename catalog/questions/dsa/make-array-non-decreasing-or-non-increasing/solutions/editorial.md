## Try every level

When a number breaks the order, we don't know what to change. We can raise it, lower the ones before it, or do some of both.

Take one direction first: the array must never go down. Fix a level, such as 4, and ask for the fewest moves that keep every number so far at 4 or lower. The next number only needs to know that cost for each level. It doesn't need the whole list.

Which levels are worth trying? Only the values already in the array. Suppose some numbers end together between two such values. Sliding the whole group one way or the other never costs more, until it reaches an array value or joins another group.

So we fill a table, one row per number and one column per level. Each cell has two choices:

- The number ends exactly on this level. Take the cell above and add the moves to get there.
- The number ends on an earlier level. Copy the cell to the left.

Keep the smaller. Then do the same with the levels in falling order, for an array that never goes up. This is dynamic programming: each answer is built from smaller ones.

The picture below fills both tables for `[6, 1, 3, 6, 4]`. Watch the last cell of each row, which is the cost so far with no limit.

<figure data-figure="every-level"></figure>

With `n` numbers and `k` different values, this takes O(n × k) time and O(k) space. With 100,000 numbers and 20,000 different values, that is 2 billion cells for each direction. We need to stop trying every level.

## Pay each clash once, with a heap

Look at just two numbers, 6 and then 1. The 6 must come down, or the 1 must go up, until they meet. The picture below tries every meeting level.

<figure data-figure="meeting"></figure>

Every level costs 5 moves, the gap between them. So we can pay the gap now and leave the level open.

With more numbers, keep the ones seen so far. A new number `x` clashes only with kept numbers above it. Take the largest. It and `x` can meet at or above every other kept number, so the others don't have to move. One gap is enough.

What do we keep after paying? If a later number is lower than `x`, both of the pair must come down to it, one move each. So the largest leaves and `x` goes in twice: once for itself, once for its partner.

We need the largest kept number at every step. A max-heap gives it quickly. For the other direction, flip every sign and run the same pass. Never going up becomes never going down, and the gaps stay the same.

The picture below runs both passes. It shows the numbers with their real signs, so the second pass has the smallest in front. Watch the orange cells: they are the moves paid.

<figure data-figure="pay-the-gap"></figure>

The first pass costs 7 and the second costs 6, so the answer is 6.

### Why the total is right

We never pay too much, because the pair can always meet without moving the others. We never pay too little either. The pair costs at least its gap, and the two copies charge both numbers again if a later one pulls them further.

Keeping `x` only once breaks this. On `[6, 1, 3, 6, 4]` that mistake returns 5. In the second pass, 1 and 3 meet at 3. Then the next 6 pulls up one of them, and the 4 pulls up the other. With one copy, that last move is never paid.

Running one pass only is the other trap. On `[8, 6, 6, 3, 1]` it returns 10, but the array already never goes up, so the answer is 0.

### Cost

Each number is put in at most twice and taken out at most once. Each of those takes O(log n), so the time is O(n log n). The heap holds one entry per number, which is O(n) space.
