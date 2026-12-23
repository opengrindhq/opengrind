## Try every reading of the stars

Without stars, this is a count. Add one for `(`, take one away for `)`. The string is balanced if the count never drops below zero and ends at zero. A star breaks that, because we don't know which way it moves the count.

So the simplest plan is to try every reading. Each star has three: `(`, `)` or nothing. Fill them in, run the count, and stop at the first reading that works.

The picture below does this for `(()*)`. The grid has a row for each character and a column for each count of open brackets. Watch the row of the star: the three readings mark three cells side by side.

<figure data-figure="every-reading"></figure>

It is correct, because no reading is skipped. But `k` stars make 3^k readings, and each one takes a walk over the `n` characters. That is O(3^k × n) time. With 40 stars there are more than 10^19 readings. The space is O(n), for the picks and the counts.

## Track the range of open-bracket counts

Look at the grid once every reading is marked. With several stars, many readings land on the same cell, and from there on they face the same characters. So which reading got there doesn't matter. Only the set of possible counts does.

That set never has a gap. A bracket slides the whole row one step. A star lets each count go one left, stay, or go one right, so a block of counts only gets wider. A block is known by its two ends:

- `low` is the fewest brackets that can be open.
- `high` is the most.

So we never try a reading. For `(`, add one to both ends. For `)`, take one from both. For `*`, take one from `low` and add one to `high`.

A count below zero means a `)` closed nothing. That reading has failed for good, so its cell must go. If only `low` drops below zero, put it back to 0 and keep the rest of the row.

The picture below runs this on the same string. Watch the last step, where -1 is crossed out and 0 is left.

<figure data-figure="range"></figure>

The answer is true when `low` ends at 0: some reading closed every bracket.

### Two ways to fail

If `high` drops below zero, the whole row is gone. Even with every star read as `(`, some `)` has nothing to close. We can stop at once, as the picture below does on `())(`.

<figure data-figure="too-many-closes"></figure>

Or the walk reaches the end and `low` is above zero. Every reading that is left has an open bracket. The picture below shows this on `(**(`, where the last bracket opens too late for any star.

<figure data-figure="still-open"></figure>

This string also catches the common slip of not putting `low` back to 0. After the second star, `low` would be -1. The last `(` would lift it to 0, and the code would wrongly say true.

Two shortcuts fail for simpler reasons. Counting the symbols without their order says yes to `))((`. Reading every star as `(` says no to `(()*)`, where the star must be nothing.

### Cost

Each character changes two numbers, so the time is O(n). Nothing else is stored, so the space is O(1). This is a greedy method: one pass, and no choice is ever tried twice.
