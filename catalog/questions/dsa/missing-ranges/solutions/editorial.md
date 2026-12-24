## Check every number in the range

The list says which numbers are present. The answer is about the numbers it leaves out, and there may be billions of those.

The simplest way is to check them all. Go from `lower` to `upper` and ask whether each number is in the list. Neighbouring missing numbers belong in one range, so remember where the open range started. Close it when a number from the list turns up, or when `upper` is reached.

The picture below checks the fourth example, one number per step. Watch how long a range stays open before it can be written.

<figure data-figure="every-number"></figure>

This is correct, because no number is skipped. The bounds can be 2 billion apart, though, while the list holds at most 100 numbers. The work grows with the width of the range: O(upper - lower + n) time, and O(n) space for the set of present numbers.

## Walk the list and emit each gap

A missing range is easy to describe without visiting it. It begins at `lower` or just after a number in the list. It ends just before a number in the list, or at `upper`. So the list and the two bounds already hold both ends of every range.

Keep one value, `want`: the first number not settled yet. It starts at `lower`. Then take the numbers in the list from smallest to largest:

- If the number is bigger than `want`, everything from `want` up to one below the number is missing. Write that range.
- If the number equals `want`, nothing is missing before it.
- Either way, the number itself is present, so `want` moves to one past it.

After the last number, one range may be left. If `want` is still at most `upper`, write the range from `want` to `upper`.

The picture below runs this on the same example. Watch the space between `want` and `num`: it turns green in one step, however wide it is.

<figure data-figure="walk"></figure>

### Why nothing is missed

The list is in increasing order. When the next number is past `want`, all later numbers are bigger still. So nothing in between can appear later, and the range is certain.

The ranges are also as few as possible. A number from the list sits between any two of them, so no two could be joined.

### The traps

- **A gap of one number.** With `nums = [0, 2]` and bounds 0 to 2, the answer is `[[1, 1]]`. Code that asks for a gap of at least two returns nothing.
- **Starting at 0.** With `nums = [5]` and bounds -3 to 6, the first range is `[-3, 4]`. Starting `want` at 0 instead of `lower` gives `[0, 4]`.
- **Stopping with the list.** The loop only writes ranges that end before a number in the list. The last range ends at `upper`, so it needs its own check. That check also covers an empty list, where the whole range is missing.

### Cost

Each number in the list is handled once with a comparison or two, so the time is O(n). The width of the range doesn't matter. Besides the answer, only `want` is stored, so the extra space is O(1).
