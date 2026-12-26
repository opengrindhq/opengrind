## Pattern

Recursion that walks down and then back up: each call writes one value, and a flag tells the next call which way to go.

## Key insight

The same value appears on the descent and on the climb, so the value alone can't say what comes next. The flag can. It changes once, at the first value that is zero or negative. The call that turns has already written that bottom, so it appears once.

## Questions that lead there

1. Show `question`. Write the series by hand for n = 6 and k = 2. Which value is the bottom?
2. With loops, how many would you write, and what would each one do?
3. Now no loops. If one call writes one value, what is left for the next call to do?
4. Show `nested-calls`, then step through it. Why is each call still waiting when the last one runs?
5. In 8, 5, 2, −1, 2, 5, 8, what comes after 2? What does a call need to know besides its value?
6. Show `walk`, then step through it. At which call does the flag change, and can it ever change back?
7. Why does the climb land exactly on n, even when k doesn't divide n?
8. When k divides n, what is the bottom? Show `past-zero`, then step through it.

## Traps

- **Going down past zero.** Ask whether zero counts as positive. Let them run `divides-evenly`.
- **Losing the bottom.** The call that turns must write its value first. Ask what the series is when n equals k. Let them run `two-equal`.
- **Stopping the climb early.** The climb stops past n, not at n. Ask what the last value must be. Let them run `two-steps`.
- **Too many open calls.** Python stops at about 1,000 by default. Ask how many calls are open when n is 3000 and k is 1. Let them run `longest-k1`.

## Prerequisites

- Functions, and what a call does with its arguments.
- Adding and subtracting with negative integers.
