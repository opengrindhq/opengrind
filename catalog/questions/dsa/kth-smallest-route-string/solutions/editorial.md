## Count the routes that start with H

The route we want is somewhere in a sorted list, but the list can be huge. The farthest cell, 15 right and 15 down, has 155,117,520 routes of 30 letters each.

The simplest way is to make every route in order and read off number `k`. That is correct, and fine for a small grid. For the farthest cell it writes billions of letters to use 30 of them.

We don't need the list, because dictionary order puts every route that starts with H before every route that starts with V. So one count settles the first letter. If at least `k` routes start with H, ours is one of them. If not, ours starts with V.

### How many routes start with H?

Say `h` right steps and `v` down steps are left. Taking H leaves `h - 1 + v` places, and `v` of them must hold V. Pick those places, and H fills the rest. The picture below counts the picks for 2 right and 2 down.

<figure data-figure="h-starts"></figure>

The number of ways to choose `v` places out of `h - 1 + v` is written C(h - 1 + v, v). It is called a binomial coefficient. The C++, Java and JavaScript code reads it from a table, where each entry is the sum of two entries in the row above. Python has `math.comb`.

### Decide one letter at a time

Call a route open if it matches the letters chosen so far. The block is the open routes with H next, and they come first. Compare the position we want with the size of the block:

- **In the block:** take H. The position stays the same.
- **Past the block:** skip the whole block and take V. Subtract its size from the position.

Then the same question repeats with one step fewer. The picture below runs this on the third example, where `k` is 6. Watch the first step skip three routes with one subtraction.

<figure data-figure="skip-blocks"></figure>

There, every H came when only one route was open. The first example shows the other case: a block is kept, and what comes after it is dropped. Its last step also shows an empty block, once no right steps are left.

<figure data-figure="keep-block"></figure>

### Why it is correct

We skip a block only when the position is past its end, so our route is never skipped. We subtract exactly the routes skipped, so the position stays true among the open routes. When the last letter is chosen, one route is open, and it is ours.

There are two easy mistakes. One is counting C(h + v, v), which takes in the routes with V next too. The other is keeping the old position after a skip. The picture below makes both on the third example.

<figure data-figure="count-too-much"></figure>

It returns HVVV, which doesn't even reach the finish. With 1 right, 1 down and `k = 2`, the first mistake alone gives HV, and the answer is VH.

### Cost

There is one count and one comparison for each letter, so the time is O(h + v), at most 30 steps. The table has 31 rows whatever the input, so it adds only a fixed cost. The answer itself takes O(h + v) space.
