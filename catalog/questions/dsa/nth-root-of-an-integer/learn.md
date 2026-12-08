## Pattern

Search a range of guesses for the one that makes a rising function hit a target, halving the range each time.

## Key insight

For a fixed `n`, a bigger guess always gives a bigger power. So the guesses can be searched in order, the way you search a sorted list. Stop multiplying as soon as the power passes the target, so it never gets huge.

## Questions that lead there

1. What is the smallest root that could fit? The largest?
2. If your guess raised to the power is too small, which guesses are now useless?
3. How many tests do you need for a range of a billion?
4. When `n` is 1, where is the root?
5. Can the power overflow if you do not stop early?

## Traps

- **Using floating point for the root.** Ask: "What does a thousand to the power of one third come out as in floating point?" Let them run `cube-of-a-thousand`.
- **Stopping the search at half of the target.** Ask: "Can the root ever be bigger than half of the number?" Let them run `first-power-of-three`.
- **Checking only that the power is near the target.** Let them run `one-billion-square`, which has no whole root.

## Prerequisites

- Integer powers and multiplication.
- Searching a sorted range by halving it.
