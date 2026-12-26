## Split on spaces and count the non-empty parts

In a tidy sentence, the segments are easy to count: one more than the spaces. This question allows untidy strings. Spaces can stand side by side, or at either end, and then that count is wrong.

On `" hi  yo "` there are 4 spaces, so "spaces plus one" gives 5. The answer is 2.

Cutting the string at every space shows what the other three are. The picture below cuts the fourth example, then checks each part. Watch where the empty parts come from.

<figure data-figure="split-parts"></figure>

So split the string on the space, and count only the parts that hold a character. A split on one space always gives one part more than there are spaces. That is why returning the number of parts makes the same mistake as "spaces plus one".

### Cost

The split reads each character once, and the parts are checked once, so the time is O(n). The parts together hold a copy of the string without its spaces, so the space is O(n). We store all that text only to ask whether each part is empty.

## Count where segments begin

We need the number of segments, not their text. Each segment has exactly one first character. So counting the first characters counts the segments.

A character is the first of its segment when two things hold:

1. It is not a space.
2. The character before it is a space, or there is no character before it.

Checking that takes one look back, so nothing else has to be stored. The picture below runs this on the same string. Watch the green boxes: each one comes right after an orange space.

<figure data-figure="look-back"></figure>

The code doesn't read the earlier box again. It keeps one flag, `previous_is_space`, a true-or-false value set at the end of each step.

### The first character

Nothing stands before the first character, so the flag needs a starting value. It starts as true, as if a space stood before the string. The picture below shows why, on `"a  b"`.

<figure data-figure="from-first"></figure>

If the flag started as false, the `a` would not be counted, and the result would be 1 instead of 2. Starting with true is safe when the string begins with a space too, because a space is never counted.

### Why it is correct

Every segment is counted once, at its first character. Its other characters follow a character that is not a space, so they add nothing. Spaces are never counted, so a gap of any width adds nothing either.

An empty string has no characters to read, so the loop never runs and the answer is 0.

### Cost

Each character is read once, with constant work, so the time is O(n). Only the flag and the count are stored, so the extra space is O(1).
