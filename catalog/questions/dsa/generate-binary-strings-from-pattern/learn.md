## Pattern

Every combination of small, separate choices, made one place at a time on one shared list.

## Key insight

A fixed digit has one choice and a question mark has two. Walk from left to right, and at each question mark finish everything under 0 before trying 1. Each answer comes out once, already in sorted order. After both digits, write the `?` back, so the next try finds a question mark there and not an old digit.

## Questions that lead there

1. Show `question`. Which characters have a choice to make, and which don't?
2. Before listing anything, how many strings should a pattern with three question marks give? What do its fixed digits add to that count?
3. Suppose you wrote every string of the full length and kept the ones that fit. For 30 characters, how many would you write?
4. Show `both-digits`, then step until the first green circle. How many ways lead on from a question mark, and how many from a fixed digit?
5. Which answer should come out next, if the list must be sorted? Step once to check.
6. Both digits are used in the last place. What must that place hold before the first question mark tries 1? Step once, then go on to the end.
7. Point at two green circles. Where do their strings first differ, and why did the smaller one come first?
8. Now a version never writes a `?` back. Which string will it lose? Show `left-over`, then step through it.
9. Could you count instead, and let each bit fill a question mark? Show `lowest-bit-first`. Which bit should fill the first question mark?
10. How many answers are there with `k` question marks, and what does saving each one cost?

## Traps

- **Leaving a digit behind.** Ask what the last place holds when the first question mark tries 1. Let them run `reuse-trap`.
- **Giving the lowest bit to the first question mark.** Ask which question mark matters most when strings are sorted. Let them run `two-question-marks`.
- **Trying 1 before 0.** Every string is there, but the largest comes first. Let them run `single-mark`.
- **Saving the shared list itself, not a copy.** In Python or JavaScript, every saved answer then changes with the list. Ask what the first saved answer holds at the end of the walk. Let them run `example-1`.

## Prerequisites

- Recursion, and how a call returns to the caller.
- Counting combinations: each separate choice multiplies the total.
