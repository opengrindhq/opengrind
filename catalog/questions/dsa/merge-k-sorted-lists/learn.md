## Pattern

Combine many sorted sequences by repeatedly merging pairs of them, so that every value is handled only a few times.

## Key insight

Merging two sorted lists is one walk over both. Folding k lists in one at a time walks the growing result again each time, but merging neighbours in rounds touches each value once per round, and there are only about log k rounds.

## Questions that lead there

1. How would you merge two sorted lists? How much work is that?
2. If you fold the lists in one at a time, how many times does the first list's values get walked?
3. What changes if you pair the lists up before merging?
4. After one round, how many lists are left? How many rounds until one is left?
5. What happens to a list when its partner runs out first?

## Traps

- **Ignoring the lists after the first two.** Ask what the code does with a third list. Let them run `three-lists-third-matters`.
- **Dropping the rest of a list.** Ask what is left over when one list is finished. Let them run `leftover-tail`.
- **Empty lists.** Ask what the merge does with a missing list. Let them run `all-empty`.

## Prerequisites

- Merging two sorted lists in one pass.
- Linked lists and relinking nodes.
- Counting how many times a repeated halving reaches one.
