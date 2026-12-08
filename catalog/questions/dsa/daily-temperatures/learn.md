## Pattern

Keep a list of days that are still waiting for an answer, and settle the ones a new day answers.

## Key insight

A day that is still waiting can only be answered by a warmer day. When a warm day arrives, it settles every waiting day that is colder than it. The waiting days stay in order by temperature, so the ones that get settled are always at the top of the list. Each day is added once and removed once.

## Questions that lead there

1. If you looked forward from every day separately, how many comparisons would that take in the worst case?
2. When a day arrives, which earlier days can it settle?
3. Does a day that has been settled ever need to be looked at again?
4. In what order are the waiting days, by temperature, from bottom to top?
5. Should the list hold temperatures or day numbers? Why would day numbers be enough?
6. How many times does each day enter and leave the list?

## Traps

- **Counting an equal day as warmer.** A day that matches the waiting one should not settle it. Ask: "Does an equal reading answer the question?" Let them run `ties-trap`.
- **Looking only at tomorrow.** The first warmer day can be several days later. Let them run `next-day-trap`.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Walking an array while keeping state from earlier items.
