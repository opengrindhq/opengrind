## Pattern

Interval dynamic programming. Find the answer for every stretch of the string, and build each one from smaller stretches inside it.

## Key insight

A turn can run on over places that later turns will cover, and running on costs nothing. So the last letter of a stretch either gets its own turn or is printed by the turn of an earlier, equal letter. Sharing leaves two smaller stretches: the part up to that earlier letter, and the letters between. Their counts just add.

## Questions that lead there

1. Show `question`. How many turns if each letter gets its own? When is that wasteful?
2. Show `print-over` with only the letters wanted. Could one turn put all three a's in place? What would it spoil?
3. Step through the rest of `print-over`. Why doesn't it matter that the first turn was wrong at two places?
4. Look at the first letter of a stretch. What are its choices?
5. If it shares a turn with a later letter, which two stretches are left? Show `every-choice`, then step through it.
6. Which stretch was solved twice there? How many different stretches does a string of n letters have?
7. Now look at the last letter of a stretch instead. Who could print it? Show `stretches`, then step through it. Before each step, ask whether an earlier equal letter is in the stretch.
8. Where the letter does come back, which two cells are added, and why are they already filled?
9. In the last step there are two earlier a's. What does each one give?
10. Which cell holds the answer?

## Traps

- **Counting blocks of equal letters.** Ask whether two blocks of the same letter could come from one turn. Let them run `sandwich`.
- **Counting different letters.** Ask whether one turn can always serve every copy of a letter. Let them run `alternating`.
- **Sharing a turn only between the two ends.** Ask about an equal letter in the middle of the stretch. Let them run `long-ends`.
- **Forgetting the letters between.** The turn that runs on covers them, so they still have to be printed on top. Let them run `example-3`.
- **Filling the rows from the top.** Ask which row the letters between are in. It is further down, so the bottom row goes first. Let them run `example-1`.
- **Recursing without saving answers.** It is correct, but far too slow at 100 letters. Let them run `max-two-letters`.

## Prerequisites

- Two-dimensional tables, filled in an order that makes every cell ready before it is read.
- Recursion that tries every choice.
- Why saving answers avoids repeated work.
