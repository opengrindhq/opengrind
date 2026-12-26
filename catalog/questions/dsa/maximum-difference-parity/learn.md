## Pattern

One pass over a list that keeps two values, the smallest and the largest, then one subtraction and one odd-or-even check.

## Key insight

Any pair can be widened until it joins the smallest and the largest value, and widening never makes the gap smaller. So only that one gap has to be measured.

## Questions that lead there

1. Show `question`. Which two values do you think are furthest apart, and how did you spot them?
2. How would you find the largest gap with no cleverness at all? Show `every-pair`, then step through it.
3. Five values gave ten gaps. About how many would 5,000 values give?
4. If you shuffle the list, does the gap between any two values change?
5. Show `widen` at its start, then add the first bar. There is a dot outside the bar. What does that tell you about this pair?
6. Step on. Each time an end moves out, can the gap get smaller?
7. When does the moving stop? Which two values are at the ends then?
8. So how many gaps do you have to measure, and what must you find first?
9. How do you tell from a gap whether it is odd? Show `split-in-twos`, then step through it.
10. What is the largest gap when the list has one value, or when all its values are equal?
11. Would it be enough to measure from the first value only? Show `from-first`, then step through it.
12. Would it be enough to measure neighbours only? Show `neighbours-only`, then step through it.

## Traps

- **Measuring from the first value only.** Ask: "Must the first value be at one end of the largest gap?" Let them run `first-element-trap`.
- **Measuring neighbours only.** Ask: "Must the two values of the largest gap be next to each other in the list?" Let them run `adjacent-trap`.
- **Starting the smallest value at 0.** Ask: "Is 0 in the list? Will any value ever replace it?" Let them run `single`.

## Prerequisites

- Reading a list in one pass while keeping a value from it.
- The remainder after dividing by 2: 1 for an odd number, 0 for an even one.
