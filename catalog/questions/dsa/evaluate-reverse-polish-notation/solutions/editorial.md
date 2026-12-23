## Collapse one operator at a time

An operator comes after its two sides, but a side can be a long piece of the list. In the fourth example, `8 2 - 1 9 - 3 / *`, the last `*` has a whole expression on each side.

One operator is always easy: the first one. No operator comes before it, so the two tokens just before it are plain numbers. They are its two sides.

Work it out, and put the result in place of all three tokens. The value of the whole expression doesn't change. Then look for the first operator again, until one token is left.

The picture below runs this on the fourth example. Watch the two green numbers: they always stand right before the operator.

<figure data-figure="collapse"></figure>

It is correct, but each pass starts from the front again. If all the numbers come first, as in `1 2 3 4 + + +`, it walks past the same numbers on every pass. Taking tokens out of the list also moves everything after them. With `n` tokens there are about `n / 2` passes, so this is O(n²) time. The copy of the list takes O(n) space.

## Keep the operands in a stack

After a pass, everything before the new value is still a list of plain numbers. So we don't need to go back. We only need to remember those numbers, in order, and read on.

Read the tokens once, from left to right:

1. A number is a finished value. Put it on top of a pile.
2. An operator takes the two values on top. The top one is its right side, and the one under it is its left side.
3. The result is a finished value too. It goes on top.

A pile where you add and take only at the top is called a stack.

The picture below runs this on the fourth example. Watch 6: it waits at the bottom while the right side of `*` is worked out above it. When `*` arrives, its two sides are on top, though the token just before it is `/`.

<figure data-figure="waiting"></figure>

### Why it is correct

An operator comes right after its right side, so that value was finished last and is on top. The left side ended just before the right side began, so its value is directly under it. Every other value on the stack belongs to a later operator and is not touched.

At the end, every operator has used its two sides. One value is left: the whole expression.

### Three slips

**The order of the two values.** The first one you take off is the right side. Swap them and `+` and `*` still work, but `5 2 -` gives -3 when the answer is 3.

**The fraction of a division.** The question truncates toward zero, which means it drops the fraction. For a positive result that is the same as rounding down. For a negative one it is not: `7 -2 /` is -3.5, so the answer is -3, but rounding down gives -4. The picture below shows the same for 2.5 and -2.5.

<figure data-figure="toward-zero"></figure>

C++ and Java integer division truncates already. Python's `//` rounds down, so the Python code divides without the signs and puts the sign back. JavaScript's `/` keeps the fraction, so it needs `Math.trunc`.

**A minus sign is not always an operator.** `-7` is a number. Compare the whole token with the four operators, not only its first character.

### Cost

Each token puts exactly one value on the stack, and each value comes off at most once. So this is O(n) time. If all the numbers come first, about half the tokens wait on the stack: O(n) space.
