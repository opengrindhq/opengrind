## Scan B for each value

Each value of `a` is somewhere in `b`, but nothing tells us where.

The simplest way is to look. Take a value of `a` and read `b` from the front until it turns up. Write down that position, counting from 1. Then do the same for the next value.

The picture below walks the first example, `a = [4, 1, 3, 2]` and `b = [2, 4, 1, 3]`. Each step fills one row of the grid, one comparison to a cell. Watch the first column: every row begins there again.

<figure data-figure="scan"></figure>

It is correct, because every value is in `b` exactly once, so each scan ends on the one right position. But look at the cost. A value at position 1 takes 1 comparison, a value at position 2 takes 2, and so on up to `n`. Every position is found exactly once, so the total is always 1 + 2 + … + n. No order of the lists makes it smaller.

For 4 values that is 10 comparisons. For 100,000 values it is about 5 billion. That is O(n²) time, which is too slow. Apart from the answer, it uses O(1) space.

The scans also waste what they learn. The scan for 4 reads the 2 at position 1, and the scan for 2 goes and finds it again.

## Record positions in one pass

`b` answers the question "which value is at this position?" We keep asking the opposite: "which position has this value?" So turn `b` round once, before answering anything.

The values are the integers from 1 to `n`. That means a value can be used as an index into a list. Make a list called `where`, with one slot for each value. Then walk `b` once. When position `j` holds `value`, write `j` into slot `value`.

The picture below does this for the same `b`. Watch where each position lands: the number read from `b` picks the slot.

<figure data-figure="fill"></figure>

Now each value of `a` needs one read. The value 4 goes straight to slot 4, which holds its position. The next picture reads all four answers and checks each one against `b`.

<figure data-figure="read"></figure>

A list that turns a permutation round like this is called its inverse permutation.

### Why it is right

Every value from 1 to `n` is in `b` exactly once. So every slot from 1 to `n` is written, and no slot is written twice. When `a` asks for a value, its slot holds the one position where `b` has it.

Two details are easy to get wrong:

- **Fill `where` from `b`, not from `a`.** On `a = [3, 1, 2]` and `b = [1, 2, 3]`, filling from `a` returns `[1, 2, 3]`. The answer is `[3, 1, 2]`.
- **Make `n + 1` slots.** Values start at 1, so slot 0 stays unused and the largest value, `n`, still has a slot. With only `n` slots, even `a = [1]` and `b = [1]` goes past the end.

### Cost

One pass over `b` and one over `a`, with constant work for each number, is O(n) time. The list `where` has `n + 1` slots, so it is O(n) space.
