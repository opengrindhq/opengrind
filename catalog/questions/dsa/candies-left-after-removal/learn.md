## Pattern

Check that the input is valid, then replace a repeated step with one piece of arithmetic.

## Key insight

The jar runs out early only when `k` is greater than `n`. If it isn't, taking `k` candies one by one lowers the count by exactly `k`, so one subtraction does it all.

## Questions that lead there

1. Show `question`. In your own words, what goes in and what comes out?
2. How would you do it by hand, one candy at a time? Show `one-by-one`, then step through it.
3. What two counts do you need to keep, and when do you stop?
4. What happens if a jar of 3 is asked for 8? Show `runs-out`, then step through it.
5. Could you have known the jar would run out before taking any candy? Which two numbers tell you?
6. If the request fits, how much does the count drop in all? Show `together`, then step through it.
7. What if someone asks for every candy in the jar? Let them answer first, then show `edge` and step through it.
8. How many steps does each way take for a jar of 10,000 and a request for 9,999?

## Traps

- **Calling the whole jar invalid.** Writing `k >= n` returns -1 when the answer is 0. Ask: "Is 5,000 more than 5,000?" Let them run `take-all-half`.
- **Subtracting with no check.** It returns -5 on `example-2`. It passes `two-ask-three`, because 2 − 3 happens to be -1. Ask what a request two over the jar would give.
- **Checking for an empty jar too late.** In the loop, testing after the last candy is taken returns -1 for the whole jar. Let them run `jar-of-one-take-one`.

## Prerequisites

- An `if` with an early return.
- A loop with a counter, for the first approach.
