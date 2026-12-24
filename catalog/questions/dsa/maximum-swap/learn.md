## Pattern

Greedy: walk from the left, make the one swap at the first place that can gain, and stop.

## Key insight

The leftmost gain is worth more than any other. A position can gain only if a bigger digit comes after it. Bring in the biggest later digit, and take its last copy, so the small digit lands as far right as it can.

## Questions that lead there

1. Show `question`. Which two digits would you swap here, and why those?
2. How would you be sure, with no cleverness at all? Show `every-swap`, then step through it.
3. How many swaps is that for nine digits? How many rows of the grid held a better number?
4. Two swaps each raise one place. Which gain is worth more, the one on the left or the one on the right?
5. What must be true of the digits after a position for a swap to raise it?
6. How could you answer that at every position without searching again? Show `last-places`, then step through it.
7. At the first place that can gain, which digit do you bring in? Show `first-gain`, then step through it.
8. That digit appears more than once. Which copy should move? Show `earlier-copy`, then step through it.
9. What do you return when the walk reaches the end without a swap?

## Traps

- **Taking the first copy of the bigger digit.** Ask: "Both copies raise the front the same. Where does the small digit land?" Let them run `first-occurrence-trap`.
- **Searching the whole number for the biggest digit.** Ask: "What if the biggest digit is already at the front?" Let them run `global-max-trap`.
- **Forcing a swap.** Starting the best at 0, not at the number given, always swaps something. Let them run `decreasing-digits`.
- **Not swapping back.** In the brute force, the next pair then starts from the wrong digits. Let them run `increasing-digits`.

## Prerequisites

- Reading a number's digits by position, and why the leftmost difference decides which number is larger.
- A pass over a list, with a small list indexed by digit.
