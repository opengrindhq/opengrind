## Pattern

Two sorted lists read together in one direction, where nothing passed is looked at again.

## Key insight

The game scores never fall. So once a game score has reached a board score, that board score can't be above any later one. Pass it for good. The rank is one more than the number of different board scores not passed yet.

## Questions that lead there

1. Show `question`. Which different board scores are above 30? So what is its rank?
2. How would you rank every game score the simple way? Show `scan`, then step through it.
3. Three players share the top score. How many places do they take? Show `every-copy`, then step through it.
4. Is a board score equal to the game score above it? Show `tie-above`, then step through it.
5. How many looks does the simple way take for 10,000 board scores and 1,000 rounds?
6. A game score of 30 reached the board's 12. Can 12 be above any later game score?
7. The board is sorted. How can one look back tell you a score is a repeat? Show `repeats`, then step through it.
8. Which board score should a game score look at first, and when can it stop? Show `pass`, then step through it.
9. Why do the white boxes need no look?
10. How many looks can there be in total, over all the rounds?

## Traps

- **Counting every copy.** Ask: "Do two players sharing the top score take two places?" Let them run `tie-top-trap`.
- **Counting a tie as above.** Ask: "What rank should a score equal to a board score get?" Let them run `equal-score-trap`.
- **Forgetting to drop the repeats before passing.** Ask: "Two equal scores are not passed yet. How many places do they take?" Let them run `value-limits-top`.
- **Running off the board.** Ask: "What is left to compare with once every board score is passed?" Let them run `all-above`.

## Prerequisites

- Sorted lists, and which values sit at each end.
- Reading two lists in one pass.
