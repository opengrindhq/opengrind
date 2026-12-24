## Pattern

Go block by block, and reverse one stretch of each block with two pointers that move toward each other.

## Key insight

Each block needs only a start and an end. The start moves on by 2k. The end is k letters later, or the end of the string if that comes first, and that covers every short last block. Inside the stretch, the two end letters need each other's places, so one swap finishes both.

## Questions that lead there

1. Show `question`. Which letters moved, and which stayed where they were?
2. Where does the second block start? Where would a third one start?
3. In the last block of this example, why does the final letter stay?
4. Now take ten letters with k equal to 4. How many letters does the last block have? Which of them reverse?
5. How could one line of code find where the reversed stretch ends, for a full block and a short one?
6. Look at one stretch. Where does its first letter belong? Which letter is there now?
7. So what single action finishes both letters? Show `swap-heads`, then step through it.
8. When is a stretch finished? Try four letters, then three.
9. What happens if the loop moves on by k, not 2k? Show `every-chunk`, then step through it.
10. How many times can one letter be swapped? What does that say about the time?

## Traps

- **Skipping the short last block.** Ask what the rule says when fewer than k letters are left. Let them run `short-tail-trap`.
- **Reversing every k letters.** Ask whether the second half of a block should move. Let them run `chunk-trap`.
- **Reversing the whole block.** Ask how many letters of a block the rule reverses. Let them run `whole-block-trap`.
- **Running past the end.** Ask where the far pointer lands when k is bigger than the string. Let them run `k-longer-than-text`.

## Prerequisites

- Strings and lists, and reading a letter by its position.
- Swapping two values.
- A loop that moves on by more than one place at a time.
