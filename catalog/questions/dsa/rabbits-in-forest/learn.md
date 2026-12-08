## Pattern

Counting how many items share a value, then splitting each count into full groups of a known size.

## Key insight

Rabbits that give the same reply share a colour group, and each group holds exactly one more than the reply. So the replies can be handled one at a time. Each reply's rabbits need as many full groups as it takes to hold them, and every group in the total counts in full, even when the asked rabbits do not fill it.

## Questions that lead there

1. If a rabbit says 3, how many rabbits of its colour must exist in total?
2. If five rabbits all say 3, can they all be in one colour group?
3. What happens when there are more of them than one group can hold?
4. Does a group that the asked rabbits only partly fill still count in full?
5. How would you organise the counting so that each reply is handled once?

## Traps

- **One group per reply.** A reply given more times than a group holds needs a second group. Let them run `trap-group-once`.
- **Rounding the groups down.** A partly filled group still holds rabbits that exist. Let them run `trap-partial-group`.
- **Forgetting the empty places.** The rabbits that were not asked fill the rest of a group. Ask why a reply of 7 forces eight rabbits in that colour. Let them run `typical-single`.

## Prerequisites

- Counting with a hash map.
- Rounding up an integer division: `(c + size - 1) / size`.
- Reasoning about a minimum by building the smallest case that works.
