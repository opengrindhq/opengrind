## Pattern

Split the characters into two piles by kind, then interleave the piles so that no two neighbours share a kind.

## Key insight

Only the sizes of the two piles decide whether an arrangement exists. The smaller pile leaves one more place than it has characters, and each place holds one character. So the sizes may differ by at most one, and a bigger pile must lead.

## Questions that lead there

1. Show `question`. In an arrangement that works, what happens if you trade one letter for another?
2. So which two numbers matter? Where would you put the characters to get them?
3. You have one digit and five letters. Where can a letter go, and how many letters fit in one place? Show `places`.
4. What would code that skips this check return? Show `no-check`, then step through it. Where does it first go wrong?
5. How far apart may the two sizes be?
6. The sizes are equal. How would you build the string? Show `equal-piles`, then step through it.
7. Now try two digits and one letter, starting with the letter. Show `letters-lead`, then step through it.
8. Which pile has to be at both ends, and why? Show `bigger-leads`, then step through it.
9. How many times do you read each character, and what do you store?

## Traps

- **Always starting with a letter.** Ask what happens when there are more digits than letters. Let them run `digits-lead`.
- **Skipping the size check.** Ask what the string looks like when there are far more letters than digits. Let them run `letters-far-ahead`.
- **Stopping when the smaller pile runs out.** Ask which character has not been added yet. Let them run `example-1`.

## Prerequisites

- Walking a string and telling a letter from a digit.
- Building a string one character at a time.
