## Pattern

Make a choice, carry on with what is left, and undo the choice to try the next one.

## Key insight

Each cut decides which pieces are still allowed for the rest of the string, so the choices affect each other. Taking the shortest piece now can use up a piece that is needed later. The safe method is to try every cut, keep track of which pieces are used, and remove a piece again once its branch is done. The string is short, so trying every cut is affordable.

## Questions that lead there

1. How many different lengths can the first piece have?
2. Does a choice for the first piece change what the rest of the string may use?
3. In aaba, what happens if the first piece is the shortest possible one?
4. When you finish one branch, what must you undo before you try the next?
5. The string has at most 16 letters. How many cuts is that, roughly?

## Traps

- **Taking the shortest unused piece each time.** Ask: "What is left for the last a of aaba?" Let them run `greedy-trap`.
- **Only keeping neighbouring pieces different.** Ask: "Is a, b, a, b allowed?" Let them run `abab`.

## Prerequisites

- Recursion over a string, with a set of pieces already used.
- Choosing an option, exploring it, and undoing the choice.
