## Pattern

Two pointers that move through both strings in the same direction, pairing their pieces one by one.

## Key insight

Pieces can't pass each other, so the first piece of `start` is the first piece of `target`, and so on. Each pair must be the same letter, and each piece may only move toward its own side: an `L` can't end right of where it started, and an `R` can't end left of where it started.

## Questions that lead there

1. Ignore the blank cells. What do the two strings have in common?
2. Can an `R` ever get past an `L`? What would have to happen?
3. For one piece, which cells can it reach?
4. If you pair the first piece of `start` with the first piece of `target`, and so on, what is left to check?
5. What should happen when one string has a piece the other doesn't?

## Traps

- **Comparing only the order of the pieces.** Ask which way each piece is allowed to move. Let them run `direction-trap`.
- **Pairing L with L and R with R separately.** Ask what stops an `R` from moving past an `L`. Let them run `crossing-trap`.
- **Forgetting the piece count.** Ask what happens when one string has a piece the other lacks, in either direction. Let them run `extra-piece` and `start-extra-piece`.
- **Mixing up which way an `L` goes.** Ask which way an `L` may step. Let them run `lone-left-wrong-way`.

## Prerequisites

- Two pointers over an array or a string.
- Saying why a pointer can skip cells that don't matter.
