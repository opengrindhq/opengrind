## Pattern

Fix the start, then take the earliest next piece each time, from answers worked out in advance.

## Key insight

Whatever comes after a later copy of a piece also comes after an earlier one. So once the first piece is fixed, the earliest middle piece and then the earliest last piece give the shortest fit.

## Questions that lead there

1. Show `question`. What do the stars do to the other letters of the pattern?
2. Can a star stand for nothing? Can a piece be empty?
3. How would you find the shortest fit with no cleverness? What gets read again and again?
4. Say the first piece is fixed, and the middle piece has two copies after it. Show `earliest-copy`, then step through it. What did the earlier copy lose?
5. So what two things do you need to know for each start?
6. How could you know the next copy from every place without scanning each time? Show `next-copies`, then step through it.
7. Why fill the rows from the right?
8. Show `every-start`, then step through it. Why does each look land just after the piece before it?
9. Is the earliest copy of the first piece also the best one? Compare the first two starts.
10. The rows need every place where a piece begins. How slow is comparing the piece at each place?
11. When a letter differs, can some letters already matched still count? Show `letters-to-keep`, then step through it.
12. Show `mark-copies`, then step through it. Which rows are never read, and why is that safe?
13. What does an empty piece match, and does the end of the text count?

## Traps

- **Stopping at the first copy of the first piece.** A later start can be followed much sooner. Let them run `first-start-trap`.
- **Letting two pieces share a letter.** Ask: "Where may the next piece begin?" Let them run `all-same-letters`.
- **Forgetting that an empty piece fits at the end of the text.** Let them run `one-letter-fit`.
- **Reading an answer of 0 as no answer.** The empty substring is a real fit. Let them run `empty-match`.
- **Keeping nothing after a full copy.** The next copy can begin inside this one. Let them run `long-pattern-large`.

## Prerequisites

- Finding one string inside another.
- Filling a list from right to left, each entry from the one after it.
- The prefix function helps, but the pictures build it from nothing.
