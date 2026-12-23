## Scan forward from each position

The next larger value may be one place ahead. It may also sit behind us, past the end of the list and round to the start.

The simplest way is to go and look. For each position, check the values after it in order, and carry on from the start when the list ends. Stop at the first strictly larger one. If all `n - 1` other values fail, the answer is `-1`.

Wrapping is easier to see on a line. Write the list twice, end to end, and a search past the end just walks on into the second copy. The picture below does this on the fourth example. In its grid, each position has `n - 1` cells: the looks it might need, one lap ahead.

<figure data-figure="scan-each"></figure>

This is correct, because it stops at the first larger value and misses none before it. But positions 1 and 3 both walk to the same 50, each on its own.

When all values are equal, every position looks all the way round. For 10,000 values that is about 100 million looks. So this is O(n²) time. Beyond the list of answers, it needs O(1) space.

## Walk the list twice with a stack

Turn the question round. Don't make each position look ahead. Let each value we read answer the earlier positions that are still waiting for it.

Which ones does it answer? **If a position is still waiting, no value read after it was larger. So from the oldest waiting position to the newest, the values never rise, and the newest is the smallest.**

So a new value checks the newest waiting position first. If that one is smaller, it has its answer, and we check the next. If it is not smaller, no older one is either, and we stop. We only add and remove at the newest end, so the waiting positions are a stack. Its values never rise from bottom to top, so it is called a monotonic stack.

One walk leaves some positions waiting: their larger value may be near the start. So we walk the list a second time. We don't need a real copy, because place `step` on the doubled line is position `step % n`. The second walk only answers. It adds nobody, since every position is already waiting or answered.

In the picture below, watch place 4. It is the first value again, and it answers two positions that the first walk couldn't.

<figure data-figure="waiting-stack"></figure>

### Why nothing is missed

A position comes off at the first larger value, because any earlier one would have taken it off already. Two walks are enough, because every position then has all the other values after it. One still on the stack at the end has waited a whole lap for nothing, so its `-1` is right.

The last picture runs the same code beside the grid of looks. A cross is a look we skip, for one of two reasons. Its row already has an answer, or a position nearer the top was not smaller.

<figure data-figure="skipped-looks"></figure>

Three slips break this:

- **Walking the list once.** On `[3, 1, 2]`, the 2 would get -1. Its answer is the 3 at the start.
- **Taking off equal values.** Writing `<=` in place of `<` lets a copy count as larger. On `[2, 2, 1]` it gives position 0 an answer of 2. The right answer is -1.
- **Storing only values.** The answer has to be written at a position, so the stack holds positions.

### Cost

One value may take many positions off, so the loop inside a loop looks slow. But each position goes on the stack once and comes off at most once. Each of the `2n` places also makes at most one check that fails. So the whole run is O(n) time.

If the list never rises, every position is on the stack when the first walk ends. So it is O(n) space.
