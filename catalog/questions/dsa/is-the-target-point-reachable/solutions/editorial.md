## Search outward from the start

The plane has no edges, and the moves go both up and down. So a route may climb far past the target and come back. When can you stop looking?

Start simple. From `(1, 1)`, try all four moves, then all four from each new point, wave by wave. Remember every point reached, so none is visited twice.

The search needs a limit, or a `false` answer never comes. Allow coordinates from 1 to twice the larger target coordinate. The next approach shows that this is always enough.

The picture below searches for `(1, 6)`. Watch how many points it collects on the way.

<figure data-figure="search"></figure>

This is correct, but the box has about 4m² points, where m is the larger target coordinate. So time and space are both O(m²). For a target near a billion, that is far too many points. And a `false` answer comes only after the whole box is searched.

## Undo moves from the target

Forwards, every point offers four moves. Backwards, we can pick one undo that always makes progress:

- **A coordinate is even.** Undo a doubling: halve it.
- **Both are odd and different.** Undo a subtraction: add the smaller to the larger. The sum is even, so it halves next, to a value below the old larger one.
- **Both are odd and equal.** Stop.

The picture below undoes moves from `(8, 12)`. Each step is one undo.

<figure data-figure="undo"></figure>

The walk reached `(1, 1)`, so the same moves played forwards reach the target. No sum went above twice the larger coordinate, which is why the search's box is big enough.

What if the walk stops at two equal odd numbers above 1? The picture below starts at `(9, 6)`. Watch the pieces of 3.

<figure data-figure="stuck"></figure>

Halving and adding both leave whole pieces of 3. That holds for any undo in any order, not only the ones we picked. So no route joins `(1, 1)` and `(9, 6)`.

Each addition and halving together cut the gap between the two numbers in half. So at most about 30 pairs pass before an extra halving. That gives O(log² m) time, a few thousand undos at most near a billion, and O(1) space.

## Check the shared factor is a power of two

The walk always ends at two equal odd numbers. They are the odd part of the greatest common divisor (gcd), the largest number that divides both coordinates. We can find that divisor directly and skip the walk.

**The gcd must be a power of two.** It starts at 1. A subtraction leaves it unchanged, and a doubling keeps it or doubles it. So every point you can reach has a gcd of 1, 2, 4, 8 and so on.

**A power of two is enough.** Its odd part is 1, so the walk back ends at `(1, 1)`.

Euclid's algorithm finds the gcd with remainders. The picture below runs it on `(8, 12)`.

<figure data-figure="shared-factor"></figure>

To test for a power of two, use `shared & (shared - 1)`. In binary, a power of two has a single 1. Subtracting 1 clears it and turns every 0 after it into a 1. So the two numbers have no 1 in common, and the result is 0. For 4 that is `100 & 011 = 0`. For 6 it is `110 & 101 = 100`, which is not 0.

### The traps

**Asking for no shared factor at all.** That rejects `(2, 2)`, which two doublings reach.

**Asking for an even shared factor.** That accepts `(6, 6)`. Its gcd is 6, which is even but still holds a 3.

### Cost

Every two remainder steps at least halve the larger number. So a billion takes about 60 steps at most. That is O(log m) time, and O(1) space for a few numbers.
