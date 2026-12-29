## Make the moves, filling one value at a time

There is no limit on moves, so we can't try them all. We need to know what a move is good for.

Write the two numbers in binary, one above the other. AND and OR treat each column on its own. If both rows have a 1, both keep it. If only one row has it, the 1 goes to the OR. The picture below makes one move.

<figure data-figure="one-move"></figure>

Two facts come out of it. First, a move never changes how many 1s a column holds. Second, the larger number gains exactly what the smaller one loses, and that raises the sum of squares. The larger number's square gains more than the smaller one's loses. If `x >= y` and we shift `d` from `y` to `x`, the sum of squares grows by `2d(x - y) + 2d²`, which is always positive.

So we want the 1s in as few numbers as possible. Give the first value every 1 it can get, by moving it against each later value and keeping the OR in front. Then do the same for the second value with what is left, and so on for `k` values.

The picture below runs this on the second example, `nums = [5, 3, 6, 10]` with `k = 3`. Watch the blue 1s pile up at the top of each column.

<figure data-figure="push-up"></figure>

This is correct, but each of the `k` values is moved against up to `n` others. That is O(n × k) time. With 100,000 of each, it is about 5 billion moves, which is too slow. The copy of the list takes O(n) space.

## Count each bit, then read off the values

Look at the last step again. Every column is a solid pile, and its height is the number of 1s the column had at the start. So we never needed the moves. The counts alone tell us the final rows.

A digit of a binary number is called a bit. If `c` numbers have some bit, its pile reaches the first `c` values. So the `i`-th largest value holds exactly the bits that at least `i` numbers had.

The picture below works out the same three values from the counts. Watch the crosses: a column drops out once its 1s are used up.

<figure data-figure="read-rows"></figure>

In code, `value` starts with every bit that appears at all. `leaving[c]` adds up the bits that exactly `c` numbers have. After value `i` is squared, we subtract `leaving[i]`, and what remains is the next value.

### Why nothing beats the piles

No column can give a 1 to more chosen numbers than its count, or to more than `k`. The piles use as many as that limit allows.

Now take any other way to share out the same 1s. One of two things is true:

- A number we didn't pick has a 1 in a column where a picked number has a 0. Give the 1 to the picked number, and the sum grows.
- Some larger picked number lacks a bit that a smaller one has. Hand that bit over, and the sum of squares grows, as we saw with one move.

So any other arrangement can be improved, and the piles can't.

### Two mistakes

The `i`-th value takes a bit when **at least** `i` numbers have it. With "more than `i`", the last 1 of every pile is lost. On `nums = [6, 1, 9]` with `k = 2`, that returns 1, but the answer is 226. The test `trap-one-off-counts` catches it.

A value can be close to 2^30, so its square is close to 2^60. That overflows a 32-bit integer. In JavaScript it also passes 2^53, where plain numbers stop being exact, so the code uses `BigInt`. The test `one-big-among-ones` catches both.

### Cost

Values up to 10^9 need 30 bits. Counting them takes 30 steps for each number, and reading off the values takes one step each. The 30 doesn't grow with the list, so this is O(n) time. The `leaving` list has a slot for each possible count, so it takes O(n) space.
