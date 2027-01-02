## Pattern

A fixed-size sliding window over a string, where a fact about dictionary order leaves one piece to check from each start.

## Key insight

Pieces with the same start differ only in length, and the shorter is the start of the longer, so it is smaller. Take the longest piece each start allows, `n - num_friends + 1` letters or up to the end of the word, and keep the largest.

## Questions that lead there

1. Show `question`. What goes in the box, and what do we take out of it?
2. Do we need every way of cutting the word, or only the pieces that can come up?
3. Pick any piece. What must be true of the letters around it for the other friends to get theirs?
4. How would you find the answer with no cleverness? Show `every-piece`, then step through it. Why are some pieces crossed out?
5. Read one row of the grid from left to right. How is each piece related to the next one? Which of the two is larger?
6. So how many pieces of a row are worth comparing?
7. With `num_friends` friends, how long can one piece be?
8. What happens to that length near the end of the word? Show `longest-only`, then step through it.
9. In that picture, `na` meets `nan`. Which wins, and why?
10. Does any of this change when there is only one friend?

## Traps

- **Returning the largest suffix.** Ask which letters are left for the other friends. Let them run `trap-largest-suffix`.
- **Forgetting the one-friend case.** With one friend nothing is cut. Ask what is in the box then. Let them run `one-friend-ab`.
- **Looking only at full-length pieces.** A short piece near the end can still start with the largest letter. Let them run `ascending-letters`.
- **A piece one letter too short.** Ask how many letters the other friends need, and count them. Let them run `lead-with-largest`.

## Prerequisites

- Slicing a string by position.
- Dictionary order: the first different letter decides, and the start of a longer string is smaller.
