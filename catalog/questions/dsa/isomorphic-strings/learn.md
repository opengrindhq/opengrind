## Pattern

Checking a relation one position at a time, where each position commits a pair of values that must stay consistent later.

## Key insight

Consistency has to hold in both directions. One table from letters of s to letters of t catches a letter that changes its partner. A second table from letters of t back to letters of s catches two letters sharing one partner. Both checks at each position are needed.

## Questions that lead there

1. At one position, what pair of letters have you just seen?
2. If that letter showed up before, what must its partner be now?
3. Could two different letters from s have landed on the same letter of t? What would catch that?
4. What if a letter stands for itself: does that break anything?
5. So what does each position need to check, and what does it need to store?

## Traps

- **Only one direction.** Ask what happens when two letters of s share one letter of t. Let them run `two-to-one-trap`.
- **Counting letters instead of pairs.** Ask whether equal counts are enough. Let them run `shape-trap`.
- **One shared table for both directions.** Ask what happens when a letter is renamed while another letter is renamed to it. Let them run `chain-rename`.
- **Refusing a letter that stays the same.** Ask whether renaming a letter to itself is allowed. Let them run `identity-trap`.

## Prerequisites

- Arrays and strings, indexed by position.
- Lookup tables keyed by a character, and checking a value against an earlier one.
