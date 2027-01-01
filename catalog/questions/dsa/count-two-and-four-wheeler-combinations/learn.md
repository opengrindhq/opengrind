## Pattern

Fix one of two unknown counts, and the other follows. Then count the choices with arithmetic, not with a loop.

## Key insight

Every vehicle takes an even number of wheels, so an odd total has no way at all. For an even total, each count of four-wheelers that fits leaves an even number of wheels, which two-wheelers use up in exactly one way. So the answer is how many counts fit, zero included.

## Questions that lead there

1. Show `question`. What makes two ways different?
2. Suppose there is one four-wheeler. How many wheels are left, and how many two-wheelers must there be?
3. So how many ways can one count of four-wheelers give? Show `every-count`, then step through it.
4. How many passes is that for a billion wheels?
5. Look at the spare column. Why is it always 0?
6. What happens with 7 wheels? Show `odd-total`, then step through it. Could any count fix the spare wheel?
7. For an even total, which counts of four-wheelers are ways?
8. What is the largest one that fits, and the smallest? How many counts is that? Show `count-the-counts`, then step through it.

## Traps

- **Forgetting the odd case.** Ask: "Can any vehicle use up a single wheel?" Let them run `five-wheels`.
- **Dividing by two instead of four.** Ask whether exactly one two-wheeler can be part of a total of 4. Let them run `four-wheels`.
- **Leaving out zero four-wheelers.** Ask what the way with only two-wheelers looks like. Let them run `eight-wheels`.
- **Returning 0 for zero wheels.** No vehicles at all is one way. Let them run `example-3`.
- **Looping over every count.** It is correct, but ask how many passes `max-wheels` takes: 250,000,001, where arithmetic takes one line.

## Prerequisites

- Division with a remainder, and rounding down.
- Telling even numbers from odd ones in code.
