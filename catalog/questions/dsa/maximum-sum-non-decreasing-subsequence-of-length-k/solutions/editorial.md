## Extend every earlier number

The largest numbers may stand in the wrong order, so we can't just take them. Trying every choice of `k` numbers is hopeless: 300 numbers have far too many.

Call a valid choice a run. It may skip numbers, but it never goes down. To extend a run, we need only its last number and its sum. So for each number, keep one sum per length: the best sum of a run of that length ending there.

A new number can come after any earlier number that is equal or smaller. Look at each of those, take its sums, and add the new number. Keep the best result for each length.

The picture below fills these sums for the first example. Watch the green columns: they are the ones the new number can extend.

<figure data-figure="sums-by-length"></figure>

### Why it is right

Take the best run of some length ending at a number, and remove that number. What is left is a shorter run ending at an earlier number that is equal or smaller. We looked at that number, and we kept its best sum for that length. No other sum there could do better.

### The traps

- Adding up the `k` largest numbers fails on `[5, 1, 2]` with `k = 2`. The answer is 3, not 7, because 5 comes first.
- Refusing equal numbers fails on `[3, 3]` with `k = 2`. The answer is 6, not -1.
- Starting the best sum at 0 fails on `[-3, -1, -7, -2]` with `k = 2`. The answer is -4.

### The cost

Each number looks at every number before it, once per length. With 300 numbers and `k` of 300, that is about 13 million steps, or O(n² · k) time. The sums take O(n · k) space.

## Best sum per length, indexed by value

Most of that work repeats one question: what is the best sum of this length among runs ending at this value or less? So store the sums by value instead of by position.

A number must not extend itself. The picture below shows why the longest length goes first.

<figure data-figure="longest-first"></figure>

With many values, each length needs more than one box. Sort the distinct values and give each a rank, from 1. In the first example, 1, 2, 3, 4 and 6 get ranks 1 to 5. The values a number can come after are then the ranks up to its own.

Cut the ranks into blocks, and let each block keep its best sum. This is a Fenwick tree, also called a binary indexed tree. The picture below shows how to read or change it. In code, block `i` covers `i & -i` ranks.

<figure data-figure="blocks"></figure>

Now each length gets its own blocks. For each number, go from length `k` down to 1. Read the length below, add the number, and offer the sum to the blocks that cover it. The picture below runs this on the first example.

<figure data-figure="sums-in-blocks"></figure>

### Why it is right

The blocks read cover every value up to the number once, and no larger value. So the best sum among them is the one the first approach found by looking at each number. A kept sum only ever rises, so a block never has to forget one.

### The cost

A read or a change touches at most about log₂ n blocks, 9 for 300 values. The time is O(n · k · log n). The space is still O(n · k): only time is saved.
