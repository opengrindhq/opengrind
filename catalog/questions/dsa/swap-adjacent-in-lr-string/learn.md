## Pattern

Two pointers, one in each string, both walking from the left and stopping only at letters.

## Key insight

A move swaps a letter with an X, never with another letter, so the letters keep their order. The first letter of start must become the first letter of result, and so on. Each pair must be the same letter, and the letter must be able to travel that way: an L to the left, an R to the right, or not at all.

## Questions that lead there

1. Show `question`. Which swaps can you make in start right now?
2. How would you find the answer with no cleverness at all? Show `search`, then step through it.
3. Why is that too slow for ten thousand characters?
4. Look down the rows of `search` at the last step, at the L and R letters only. What never changes?
5. Why can't two letters ever pass each other?
6. So which letter of result must the first letter of start become? And the second?
7. You have one such pair. What must be true for the letter to get from its place in start to its place in result? Show `pairs`, then step through it.
8. How do you reach the next pair when X's are in the way?
9. The letters match, but the line leans the wrong way. What then? Show `wrong-way`, then step through it.
10. The two letters differ. Can later moves fix that? Show `wrong-order`, then step through it.
11. What if one string has a letter left and the other has none?
12. Every pair passes. In what order could you make the moves so that no letter blocks another?

## Traps

- **Counting the letters only.** Ask: "Can the R get past the L in `LRXLX`?" Let them run `order-breaks-later`.
- **Forgetting which way a letter moves.** Ask: "Which way would the R have to go?" Let them run `blocked-right`.
- **Turning the check round for L.** Ask: "Is an L's place in result to its left or to its right?" Let them run `left-walk`.
- **Stopping when one string runs out.** Ask: "Which letter has no partner?" Let them run `extra-letter-at-end`.

## Prerequisites

- Reading a string by position.
- A loop that moves two positions at different speeds.
