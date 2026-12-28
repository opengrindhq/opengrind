## Scan right from each position

Every value has a count, and we need the first later value with a higher one. The count covers the whole list, so nothing can be answered until every value has been counted.

Count first, in one pass with a hash map. Then write the count of each position's value in a list, `counts`. From here on, the values themselves hardly matter. We compare counts, and use the value only when we write an answer.

The simplest way to answer is to go and look. From each position, walk right and stop at the first higher count. If the walk runs off the end, the answer is `-1`.

The picture below does this on the first example. Each bar is as high as its count, so we are looking for the first taller bar.

<figure data-figure="scan-each"></figure>

This is correct, because it stops at the first taller bar and skips none before it. But look at the blue cells: one position can look at everything on its right and find nothing.

If every value appears equally often, no walk ever stops early. For 100,000 values that is about 5 billion looks. So this is O(n²) time. The counts take O(n) space.

## Sweep from the right with a stack

Many of those looks can't help. Take positions 2 and 3 in the example, with counts 2 and 1. Everyone further left meets position 2 before position 3. If position 3 is tall enough for them, so is position 2, and it is nearer.

**So a position is ruled out once a nearer one is at least as tall.** It can never be the answer for anyone further left.

To use this, go from right to left. The picture below fills the same grid that way. Watch the crosses: each one is a look we never take.

<figure data-figure="ruled-out"></figure>

Now go back to the step for position 3. The orange, green and blue bars are the positions still in the running. From left to right they get taller. That is true at every step, because any that didn't would have been ruled out. So the ones that are not taller than a new position are the nearest ones. We remove from the near end, and add there too.

That is a stack, with the nearest position on top. Each position does three things, in this order:

1. Take off the top while its count is not higher.
2. Read the answer from the new top, or keep `-1` if the stack is empty.
3. Go on top.

<figure data-figure="stack-walk"></figure>

A stack kept in order like this is called a monotonic stack. Here the counts always rise from top to bottom.

### Why nothing is missed

A position comes off only when a nearer one is at least as tall, so no one further left needs it. The new top is the nearest position left, and it is taller. So it is the first taller bar.

Three slips break this:

- **Keeping an equal count.** Writing `<` in place of `<=` lets an equal count answer. On `[5, 6, 6, 5]` every count is 2, so every answer is `-1`. The slip gives position 0 the answer 6.
- **Taking off only one.** With `if` in place of `while`, the next one down is never checked. In the example, position 2 would take off position 3 and then answer with position 5, which is only equal.
- **Going on the stack too early.** A position that is already on top when it reads its answer finds itself.

### Cost

There is a loop inside a loop, but each position goes on the stack once and comes off at most once. So all the removals together are at most `n`. With one counting pass, this is O(n) time.

The hash map, the counts and the stack each hold at most `n` entries, so it is O(n) space.
