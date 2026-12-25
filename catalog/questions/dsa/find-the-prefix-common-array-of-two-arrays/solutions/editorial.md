## Count the overlap of each prefix

Both lists hold the same numbers, but in different orders. A number can turn up early in one list and late in the other, so the two parts we compare keep changing.

The simplest way takes each position by itself. Read both lists from the start up to that position. The part read is called a prefix. Put each prefix in a set, and count the numbers that are in both sets.

The picture below runs this on the last example, `a = [2, 4, 1, 3, 5]` and `b = [4, 5, 1, 2, 3]`. Watch the grid. Each answer reads one position more than the answer before it, and all the others over again.

<figure data-figure="each-prefix"></figure>

It is correct, because each answer is counted straight from its definition. But position `i` costs `i + 1` reads of each list. That adds up to O(n²) time, with O(n) space for the sets. At 50 numbers it is fast enough. It is still wasteful: only one position in each row is new.

## Running count of shared values

Follow one number, say 4. It is in `b` at position 0 and in `a` at position 1. From position 1 on, both lists have shown it, and that never changes.

So every number joins the count once, **at the later of its two positions**. At each position only two numbers arrive, one from each list. They are the only ones that can join.

To know whether a number has arrived in the other list, keep a flag for each number and each list. Then, at each position:

1. Set the flag of `x`, the new number from `a`, and of `y`, the new number from `b`.
2. If `x` and `y` are the same number, add 1.
3. If they differ, add 1 when `b` has shown `x`, and add 1 when `a` has shown `y`.
4. Write down the count.

The picture below draws each flag as a light, on the same example. Watch for the second light of a number: that is the moment it turns green and joins the count. In the grid, the crossed cells are the reads we no longer make.

<figure data-figure="lights"></figure>

A total carried along like this is called a running count.

### Why each number counts once

A number has two flags, and each one is set once, since no list repeats a number. The step that sets the second flag adds 1. No other step looks at that number, so it is never missed and never counted again.

Two mistakes come close:

- **Checking only the number from `a`.** This misses a number that `a` showed first and `b` shows later. On `a = [1, 2]`, `b = [2, 1]` it ends at 1, but the answer ends at 2.
- **Counting `x` and `y` when they are the same number.** Both checks succeed, so one number adds 2. On `a = [1, 3, 2]`, `b = [1, 2, 3]` it starts at 2, but the answer starts at 1.

### Cost

Each position sets two flags and makes at most three checks. That is constant work, so the whole walk is O(n) time. The two lists of flags hold `n + 1` entries each, so it is O(n) space.
