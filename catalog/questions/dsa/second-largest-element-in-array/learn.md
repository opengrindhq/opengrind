## Pattern

One pass over the list that keeps the best value and the best value below it.

## Key insight

The second value changes in two cases: a new value sits strictly between the current second and the current largest, or a new largest value arrives. A value equal to the largest is not a new distinct value. When a bigger value arrives, the old largest drops down to become the second.

## Questions that lead there

1. Sort the list and read the value second from the top. What goes wrong when the top value repeats?
2. Do you need the whole sorted order, or only the top value and the one below it?
3. When a new biggest value arrives, where does the old biggest go?
4. When a value is smaller than the biggest, when should it replace the second?
5. What should the answer be when there is no second distinct value at all?

## Traps

- **Repeated top value.** Ask whether a copy of the biggest value is a different value. Let them run `repeated-top-trap`.
- **Negative values with a -1 start.** Ask what the starting value for the answer should be when the answer can be negative. Let them run `negative-pair`.
- **All values equal.** Ask what the answer is when there is no second distinct value. Let them run `two-equal`.

## Prerequisites

- Simple loops over an array and comparisons.
- Knowing what a distinct value is.
