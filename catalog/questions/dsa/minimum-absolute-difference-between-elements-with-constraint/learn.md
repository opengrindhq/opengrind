## Pattern

Walk the list once. Let each earlier position in when it becomes far enough away, and keep the values let in sorted.

## Key insight

For one number, only two of the values let in can win: the nearest one below it, or equal to it, and the nearest one above it. Each step to the right lets in exactly one more position, and none ever has to leave.

## Questions that lead there

1. Show `question`. Which positions can pair with position 0? Which can't?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100,000 numbers and a small `x`?
4. Now take only the last position. Show `two-sides` up to the number line. Which values are worth comparing with it?
5. Why can no value behind the first one on each side win? Show the rest of `two-sides`.
6. When you move one position to the right, which positions become far enough? Does any stop being far enough?
7. So what has to be kept, and in what order? Show `sweep`, then step through it.
8. At 5's turn, why is 4 not used, when it is only 1 away?
9. What if your language has no sorted set? Show `blocks`. Which counts change when one value is let in?
10. How do you find a value when you only know its number in line? Show `find-by-number`, then step through it.

## Traps

- **Comparing only positions exactly `x` apart.** Ask: "Is a pair further apart than that allowed?" Let them run `exact-gap-trap`.
- **Letting a position in too early.** Ask which positions are far enough at this moment. Let them run `example-4`, where the neighbours 4 and 5 give a wrong 1.
- **Looking only at the nearest value below.** Ask what is on the other side. Let them run `example-4`, where 18 needs the 20 above it.
- **Letting a position pair with itself when x is 0.** Ask what the smallest allowed distance really is. Let them run `no-gap-zero`, where the wrong answer is 0.

## Prerequisites

- Binary search in a sorted list.
- What a sorted set offers: insert a value, and find its nearest neighbours, in O(log n) steps.
