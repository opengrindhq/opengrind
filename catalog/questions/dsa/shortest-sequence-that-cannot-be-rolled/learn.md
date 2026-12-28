## Pattern

Greedy, in one walk: cut the rolls into pieces, each ending as soon as it has shown every face, and count the complete ones.

## Key insight

A complete piece can give any face, so each one lets every sequence be one face longer. The face a piece shows last makes a sequence wait through the whole piece. So one face more than the number of complete pieces can always fail.

## Questions that lead there

1. Show `question`. When can a sequence be taken from the rolls?
2. To test one sequence, which roll should give its first face? Why the earliest?
3. How would you find the answer with no cleverness at all? Show `every-sequence`, then step through it.
4. How many sequences of length 6 are there with 10 faces?
5. What must be true of the rolls for every sequence of length 1 to fit?
6. Read from the start. Where is the first moment you can be sure of that? What could you do with the rolls after it?
7. What do two stretches like that tell you about sequences of length 2? Show `walk`, then step through it.
8. Which face would make a sequence wait longest in the first piece? And in the second?
9. After the last complete piece, which face can you ask for that is sure to fail? Show `one-longer`, then step through it.
10. So what is the answer, in terms of the number of complete pieces?

## Traps

- **Never emptying the set.** Ask what the set holds when the second piece begins. Let them run `trap-stale-faces`, then show stale-faces and step through it.
- **Returning the number of complete pieces.** Ask whether a sequence of that length can fail. Let them run `single-face-one-roll`, where one piece is complete and the answer is not 1.
- **Counting the leftover rolls as a piece.** Ask which face the leftover is missing. Let them run `three-faces-tail`.
- **Using how often the rarest face was rolled.** Ask whether the order of the rolls matters too. Let them run `mostly-ones`.

## Prerequisites

- Sets, and how many different items one holds.
- Taking a sequence from a list in order, with gaps allowed.
