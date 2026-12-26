## Pattern

A fixed-size sliding window: one window of three letters for each start, checked with three comparisons.

## Key insight

The length is fixed, so each start names one window. Three letters make only three pairs, so three comparisons settle a window.

## Questions that lead there

1. Show `question`. Which three-letter substrings can you read off this string?
2. How many substrings of any length does a string of 100 letters have, and how many of them have three letters?
3. If I tell you only where a three-letter substring starts, what else do you need to know?
4. What is the last start that has room for three letters?
5. Call the letters first, second and third. Which pairs must you compare to know that none match?
6. Show `every-window`, then step through it. Why does the window at start 0 fail when no neighbours match?
7. What happens if we leave out one of the three comparisons? Show `neighbours-only`, then step through it.
8. If the same window appears at two places, how many times does it count? Show `kept-once`, then step through it.
9. What does the loop do when the string has only two letters?

## Traps

- **Comparing only neighbours.** Ask which two letters of "aba" match, and whether the check compares them. Let them run `palindrome-sandwich`.
- **Keeping windows in a set.** Ask what a set does with a second copy. Let them run `repeated-valid-windows`.
- **Stopping one start early.** Ask how many windows a string of exactly three letters has. Let them run `three-chars-distinct`.
- **Reading past the end of a short string.** In C++ the length has no sign, so `length() - 2` on one letter becomes a huge number. Ask how many windows one letter has. Let them run `single-char`.

## Prerequisites

- Positions in a string, counted from 0.
- One loop, and comparing two letters.
