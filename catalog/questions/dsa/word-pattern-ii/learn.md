## Pattern

Backtracking over choices, where each choice is made once and undone when it leads nowhere.

## Key insight

A letter's piece is chosen once and reused, and no piece can belong to two letters. Checking both directions of the mapping at each step keeps the search honest.

## Questions that lead there

1. For the first letter of the pattern, how many pieces could it stand for?
2. What must happen the second time the same letter appears?
3. Can two different letters stand for the same piece? Does the rule allow it?
4. If a choice leads to a dead end, what must you do before trying the next one?
5. How does the search end when it succeeds?

## Traps

- **Two letters, one piece.** Ask: "Can two different letters both stand for the same piece?" Let them run `same-piece`.
- **One character per letter.** Ask: "Must every letter stand for a single character?" Let them run `word-pieces`.
- **Repeated letters.** Ask: "If the second letter already has a piece, does a new piece fit?" Let them run `repeat-clash`.

## Prerequisites

- Recursion with a clear base case.
- Maps and sets used as state that is undone on backtrack.
