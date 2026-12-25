## Pattern

Turn the days into running totals. Keep only the starts worth using on a stack, then pair them with ends in one walk from the last end back.

## Key insight

An interval is good exactly when the running total ends higher than it started. A start is useful only if its total is lower than every total before it.

## Questions that lead there

1. Show `question`. When is an interval good, and what do we want from it?
2. How would you find the answer with no cleverness? Show `every-interval`, then step through it.
3. How many intervals is that for 10,000 days?
4. Score a tiring day +1 and any other day −1. What does the running total look like? Show `totals`, then step through it.
5. How do you tell from two points on the line if the interval between them is good?
6. Point 1 is at −1 and point 2 is at 0. Could the longest interval ever start at point 2?
7. So which points are worth starting from? Show `useful-starts`, then step through it.
8. You want the farthest end for each start. From which side should you walk the ends?
9. An end is not above the lowest start left. Does it need to try the others? Show `scan-ends`, then step through it.
10. Can one end pair with more than one start? Show `several-starts`, then step through it.

## Traps

- **Dropping days from the left as soon as an interval stops being good.** Ask whether it can become good again later. Let them run `window-trap`.
- **Pairing only one start with each end.** Ask what the same end could do with the next start. Let them run `window-trap`.
- **Looking for equal counts.** Ask whether two tiring days and one other day make a good interval. Let them run `balanced-trap`.
- **Counting exactly 8 hours as tiring.** Ask what the rule says about 8. Let them run `single-rest`.

## Prerequisites

- Running totals, and how the difference of two gives the total of the days in between.
- A stack: add and take off at the same end.
