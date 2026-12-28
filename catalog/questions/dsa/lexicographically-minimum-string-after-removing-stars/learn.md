## Pattern

A greedy choice at each star, with one stack of positions for each letter to find that choice quickly.

## Key insight

The rules fix which letter a star deletes. Only the copy is ours to choose. Nothing between two copies of the smallest letter is smaller than it, so letting those letters slide forward never helps. Delete the copy closest to the star. It is on top of its letter's stack.

## Questions that lead there

1. Show `question`. What does the first star delete? Is there any choice?
2. What stands to the left of the second star by then? Which letter must it delete?
3. There are two copies of that letter. What is left after deleting each one? Show `which-copy`, then step through it.
4. Can a letter between the two copies be smaller than them? So which copy should always go?
5. How would you find that copy with no cleverness at all? What does that cost with 50,000 letters and then 50,000 stars?
6. Which two things does a star need to know about the letters behind it?
7. If you write down each letter's positions as you read, where in that list is the copy a star wants? Show `piles`, then step through it.
8. At the last star, why is pile a skipped? Why position 4 and not position 0?
9. A later star may delete the same letter again. Why can't that make our choice worse?

## Traps

- **Deleting the earliest copy.** Ask what slides into the gap it leaves. Let them run `aba-trap`.
- **Deleting the letter right before the star.** Ask whether that letter is always the smallest. Let them run `one-star`.
- **Looking at letters after the star.** Give them three characters: b, a star, then a. Ask which letter the star may delete, and what is left.
- **Leaving a deleted position on its stack.** Ask what the next star finds there. Let them run `two-stars`.

## Prerequisites

- A stack: adding and removing at the top only.
- Comparing two strings in dictionary order.
