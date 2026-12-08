## Pattern

Count how often each value appears, then work out the cheapest way to clear each count.

## Key insight

Values don't interact. A value with `c` copies needs at least `ceil(c / 3)` moves, because one move takes at most three copies. Triples plus a pair or two reach that bound: a leftover of two copies is one pair, and a leftover of one copy is fixed by swapping one triple for two pairs (four copies = two pairs). So a single copy is the only count that can't be cleared.

## Questions that lead there

1. Does the position of an entry matter, or only how many copies of each value there are?
2. For one value with five copies, what is the fewest moves? Which mix of pairs and triples gets there?
3. Why can't a single move take more than three copies?
4. What does a count of four cost? Six? Seven?
5. Is there any count that can never be cleared?
6. How would you total the cost over all the values?

## Traps

- **Pairs first.** Ask what happens to three copies of one value. Let them run `triple`.
- **Pairs counted as two moves.** Ask how many entries one pair removal takes out. Let them run `two-equal`.
- **Forgetting the single copy.** Ask what happens when a value appears only once. Let them run `two-distinct`.

## Prerequisites

- Building a table from values to counts in one pass.
- Ceiling division, and why three copies per move is the most a move can take.
