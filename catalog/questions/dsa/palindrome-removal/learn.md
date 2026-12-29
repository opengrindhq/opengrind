## Pattern

Interval dynamic programming. Find where the first value's move ends, and build the answer for each stretch from shorter ones.

## Key insight

Two equal ends can wait for each other. While they stand, the values between them are thinned until what stays is a palindrome. Then the ends and what stays leave in one move.

## Questions that lead there

1. Show `question`. What can one move take out? What happens to the gap?
2. How would you find the fewest moves with no cleverness at all? How many orders is that?
3. What if we always clear the front? Show `front-first`, then step through it. Which two values should have shared a move?
4. Which value would you remove first instead, and what does the closed gap give you?
5. Say the two ends will leave together. Must everything between them go first? Show `thin-out` up to the two equal ends.
6. If one value stays, what must happen to everything before it? What does it need further on? Step through the rest of `thin-out`.
7. Which counts in that sum are about shorter stretches?
8. If the first value's move ends in the middle of the list, what is left to solve?
9. So in which order would you solve the stretches? Show `stretches`, then step through it.
10. In its last step, what are the two choices, and why does the second win?

## Traps

- **Clearing the front first.** Ask: "Could that first value have waited for an equal one?" Let them run `prefix-greedy-trap`.
- **Pairing two ends only when the block is already a palindrome.** Ask what a move in the middle could do first. Let them run `prefix-greedy-trap`.
- **Emptying the middle before pairing the ends.** Ask what may stay in the centre. Let them run `whole-palindrome`.
- **Trying only the two ends of a stretch as a pair.** The first value's move can end earlier, with more list after it. Let them run `two-blocks`.
- **Counting nothing for two equal neighbours.** With nothing between them the pair still costs one move. Let them run `pair-equal`.

## Prerequisites

- What a palindrome is, and how to check one.
- Filling a table where each cell uses cells filled earlier.
