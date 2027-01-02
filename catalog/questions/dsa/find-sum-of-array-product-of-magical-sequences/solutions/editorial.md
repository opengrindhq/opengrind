## Build every list of picks

Every pick matters twice. Its position adds a power of two to the sum, and its value multiplies the product. Whether a list counts depends on the whole sum, so no pick can be judged alone.

The simplest way is to build every list. Try each position for each pick, and keep the sum and the product as you go. When all `m` picks are made, count the ones in the sum. If there are `k`, add the product.

The picture below does this for the second example, with two picks from two positions. Each circle is the sum so far. Green lists count, and crossed-out ones don't.

<figure data-figure="every-list"></figure>

It is correct, because no list is skipped. But there are `n^m` lists, so it takes O(n^m · m) time. With 30 positions and 20 picks it never finishes. The recursion needs O(m) space.

## Split the picks between the positions

Look at the two crossed-out lists. They hold the same picks in another order, so they have the same sum and the same product. All that matters is how many picks each position gets.

So list each split of the picks once, and multiply by its number of orders. That is `m!` divided by the factorial of each position's count. Two picks of one position and one of another give 3! ÷ (2! · 1!) = 3 orders.

We can also add up the sum one position at a time, as in column addition. Position `i` stands for bit `i`. An odd total in that column writes a one. Half the total, rounded down, is carried to the next column.

The picture below splits three picks between values 24 and 6, and wants exactly one 1. Watch the last column: a carry past the end is part of the sum too.

<figure data-figure="splits"></figure>

This tries `C(n + m - 1, m)` splits, and each takes O(n) work. That is far fewer than the lists, but still about 28 trillion at the limits. Space is O(n + m).

## Count picks per position with a carry state

Suppose we have handled the first few positions. To finish the addition, we need only three numbers: the picks made, the carry, and the ones written so far. How we got there no longer matters.

So splits that agree on those three numbers can be added into one total and carried on together. Each set of three numbers is a state, and filling in totals state by state is called dynamic programming.

For each position, take every state and try each count `c` of picks that still fits:

- The column's total is `carry + c`. It writes its last bit and carries the rest.
- The state's total is multiplied by `value^c / c!`. Multiplying by `m!` at the very end turns those divisions into the number of orders.

The picture below runs the fourth example: three picks, one 1 wanted. Each step moves the purple state on the left to the blue states on the right. Watch step 3, where two different splits meet in one state.

<figure data-figure="states"></figure>

A state with more than `k` ones is dropped, because ones are never unwritten. At the end, keep the states with all `m` picks, and count the ones in the carry as well.

### Why it is correct

Each split follows exactly one path through the states, so it is added once. Its product and its divisions build up along that path.

Forgetting the final carry is the usual mistake. On `m = 2, k = 1, nums = [3]` the sum is 2, and its only one sits in the carry. That version returns 0, but the answer is 9.

Division doesn't work on remainders. Multiply by the inverse of `c!` instead, which is `c!` to the power `1000000005` modulo `1000000007`.

### Cost

The carry never passes `m`, so there are O(m² · k) states for each position. Each tries up to `m + 1` counts. That is O(n · m³ · k) time. Only two sets of states are kept, so space is O(m² · k).
