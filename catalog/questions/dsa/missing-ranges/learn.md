## Pattern

A sorted list with holes in it. Report the holes as ranges.

## Key insight

Only the gaps between present numbers need work. Keep the next value you expect. Each present number either matches it or closes off a gap that runs up to one below it. A last gap runs up to the upper bound.

## Questions that lead there

1. If you visited every number from the lower bound to the upper bound, how long would that take with a range of two billion?
2. Which numbers in the range are actually in the list? Which are not?
3. Between two present numbers, what does the missing stretch look like?
4. What is the first number that could start a missing range? How do you know it is missing?
5. After the last present number, what is still missing?
6. What about a gap of exactly one number?

## Traps

- **Skipping a single missing number** (`single-gap-trap`). Ask: "A gap of one number is still a missing range. Should it appear?"
- **Starting at zero** (`lower-bound-trap`). Ask: "Where does the first missing range begin? Can it be below zero?"
- **Forgetting the end.** Ask what is still missing after the last number in the list. Let them run `missing-tail`.
- **Empty list.** With no numbers, the whole range is missing. Let them run `empty-whole-range`.

## Prerequisites

- Walking a sorted list with one running value.
- Writing inclusive ranges and their lengths correctly.
