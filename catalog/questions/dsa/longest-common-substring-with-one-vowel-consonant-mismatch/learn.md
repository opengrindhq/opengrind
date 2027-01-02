## Pattern

A sliding window along each diagonal, one diagonal for each way to line the two strings up.

## Key insight

Fix how the strings line up, and a match is a stretch of neighbouring pairs. A second allowed mismatch drops only the older one. A vowel against a consonant empties the window.

## Questions that lead there

1. Show `question`. Which pairs of different letters may be the one mismatch, and which may never be in a match?
2. How would you find the longest match with no cleverness at all? Show `every-start`, then step through it.
3. Which comparisons did it make more than once? What do those starts have in common?
4. Line the strings up one way, so each letter faces one other letter. What is a match now? Show `second-mismatch` with only the strings.
5. Walk from the left. What does one allowed mismatch do to the match? Show the first mismatch.
6. Now a second mismatch arrives. Which letters have to go, and which can stay? Show the second mismatch, ask, then show what is dropped.
7. What if the pair is a vowel against a consonant instead?
8. How many ways are there to line the strings up? Show `every-line`, then step through it.
9. Each pair of letters is now compared once. What does that cost for two strings of 1,000 letters?

## Traps

- **Restarting at the second mismatch.** Ask which letters between the two mismatches stopped matching. Let them run `example-4`: it returns 4, not 6.
- **Allowing any mismatch.** A vowel against a consonant can never be in a match. Let them run `abb-aebc`: it returns 3, not 2.
- **Counting the pair that empties the window.** After a vowel against a consonant, the window starts after that pair, not at it. Let them run `hat-hbt`.
- **Treating y as a vowel.** Here it is a consonant. Let them run `y-is-a-consonant`.
- **Lining the strings up only at their first letters.** A match can start at different places in the two strings. Let them run `shifted-match`.

## Prerequisites

- Walking a string by position.
- A window with a start and an end, and when to move its start.
