## Sign mask on the difference

With an `if` this is one line: ask which number is smaller, then return them in order. Without one, the code must do exactly the same work for every pair. So the choice has to come out of the arithmetic.

Start with a fixed guess: `b` is the minimum and `a` is the maximum. For some pairs that is right. For the others the two are the wrong way round, and we need to repair them.

The difference `a - b` tells us which case we have. It is negative only when `a` is the smaller number, so only when the guess is wrong. It is also exactly how far apart the two numbers are. Adding it to `b` gives `a`, and taking it from `a` gives `b`.

The picture below makes the guess on two pairs, then repairs the one that needs it.

<figure data-figure="guess-then-fix"></figure>

So one formula covers both cases: `low = b + fix` and `high = a - fix`. The fix is `a - b` when that is negative, and 0 otherwise.

### Getting the fix without asking

"When it is negative" still sounds like an `if`. The bits of the number can answer it instead.

A 32-bit integer keeps its sign in the leftmost bit, called the sign bit: 1 for a negative number, 0 otherwise. Negative numbers are stored in two's complement, the form in which -1 is all ones. Shifting right with `>>` moves every bit to the right and fills the emptied places with copies of the sign bit. This is an arithmetic shift. After 31 places, only copies are left: all ones (-1) or all zeros (0).

That result is a mask. The operator `&` gives 1 only where both bits are 1. So all ones keep the whole difference, and all zeros wipe it out.

<figure data-figure="mask-bits"></figure>

Now the code has every piece. The picture below runs it on three pairs at once.

<figure data-figure="same-steps"></figure>

### Why it is correct

There are only two cases. If `a < b`, the fix is `a - b`, so `low = b + (a - b) = a` and `high = a - (a - b) = b`. If `a >= b`, the fix is 0, so `low = b` and `high = a`. Equal numbers fall in the second case, and either order is right for them.

The two signs matter. A common slip adds the fix to both numbers.

<figure data-figure="fix-added-twice"></figure>

The test `small-trap` catches it: for 3 and 7 the slip returns `[3, -1]`.

### Details of the shift

- **Range.** Both numbers are between 1 and 10^9, so the difference always fits in 32 bits. With any 32-bit integers allowed it might not, and the sign would come out wrong. Then use 64-bit integers and shift by 63.
- **Which shift.** Java and JavaScript also have `>>>`, which fills with zeros. It turns a negative difference into 1, not -1, so the mask no longer keeps every bit.
- **Python.** Its integers have no fixed size, but `>>` still copies the sign. Any difference here is smaller than 2^31, so 31 places leave -1 or 0.

### Cost

Every call does two subtractions, a shift, an `&` and an addition, whatever the numbers are. That is O(1) time. It keeps five numbers, so O(1) space.
