## Write down every match

Finding one match is easy. The hard part is knowing which match is the first and which is the last, when there may be many or none.

The simplest way is to write them all down. Read the string from left to right, and add the position of every match to a list. Positions go in from smallest to largest, so the answer is the two ends of the list.

The picture below looks for `a` in `banana`. Watch the list grow, then see which entries the answer uses.

<figure data-figure="every-match"></figure>

If the list is empty, there is no match, so return an empty list. Check this before reading the ends, because an empty list has none.

This reads each character once, so it takes O(n) time. But a string of 100,000 equal letters fills the list with 100,000 positions, so it needs O(n) extra space. We use only two of them.

## Single pass

The positions between the two ends never matter. So keep two numbers, `first` and `last`, instead of the list. Both start at -1, which means "not found yet".

Each match then does one or both of these:

- If `first` is still -1, no match came before this one. Set `first` to this position, and never change it again.
- Set `last` to this position, every time. We read left to right, so the newest match is the furthest right.

The picture below runs this on the same string. Watch the two arrows: they land together on the first match, then only `last` moves on.

<figure data-figure="two-numbers"></figure>

### When nothing matches

A character that never appears leaves both numbers at -1. The picture below looks for `z` in `Hello`.

<figure data-figure="no-match"></figure>

So the last thing the code does is check `first`. If it is still -1, return an empty list. Returning `[-1, -1]` is wrong, and the test `example-2` catches it.

### Why it's correct

Every character is read once, in order. `first` changes only when no match has been seen, so it holds the earliest one. `last` changes at every match, so after the final character it holds the latest one. With a single match, both numbers were set by it, so they are equal.

Position 0 is a real answer. A check such as `first > 0` treats a match at the start as "not found". On `zabcz` with `z` it returns an empty list, but the answer is 0 and 4. Test for -1, or for a negative number.

Compare the characters exactly as they are. On `aAaA` with `A`, ignoring case gives 0 and 3. The answer is 1 and 3.

### Cost

Each of the `n` characters is read once, with constant work for each, so this is O(n) time. Besides the input we keep two positions and a counter, so it is O(1) extra space.
