## Pattern

Count what must go first, then search only among the ways to remove exactly that.

## Key insight

The fewest removals leave a valid string, and that forces how many closing and how many opening parentheses must go. Count them in one left-to-right scan. Then a search that keeps the count right and the balance above zero is much smaller than trying every removal.

## Questions that lead there

1. How many ways are there to delete some of the parentheses in a 20-parenthesis string? Is trying them all practical?
2. Read the string from left to right. Which closing parenthesis has nothing to close? Which opening parenthesis is still waiting at the end?
3. Do those counts tell you how many parentheses must go, even before you pick which ones?
4. When you keep a closing parenthesis during a search, what must be true just before it?
5. If two deletions leave the same string, how many times should it appear in the answer?

## Traps

- **Only one answer.** When two different opening parentheses could go, both answers count. Ask whether the first choice you find is the only one. Let them run `two-choices-of-open`.
- **The same answer twice.** Removing either of two equal parentheses gives the same string. Ask what the answer list should contain. Let them run `pair-and-stray`.
- **A stray closing parenthesis.** A closing one that has nothing open before it can never stay, even after a valid pair. Ask what the string looks like with it kept. Let them run `swapped-stray`.

## Prerequisites

- Matching brackets with a running count.
- Recursion that tries a choice and undoes it.
- Sets, for keeping each answer once.
