## Pattern

Counting how many copies each value has, then finding the fewest moves for each count on its own.

## Key insight

A move takes equal values only, so different values never affect each other. A move takes at most three copies, so a count needs at least a third of itself, rounded up, in moves. Any count of two or more can meet that number: use triples, one pair if two copies are left over, or two pairs in place of one triple if one copy is left over. A single copy can never go, so it makes the answer `-1`.

## Questions that lead there

1. Show `question`. Can one move take a 6 and an 8 together? So what do the 8s have to do with the 6s?
2. What do you need to know about the 6s: where they stand, or how many there are?
3. How would you find that number for every value, in the simplest way? Show `recount`, then step through it.
4. Stop at the step with four copies. What goes wrong if you take a triple? What works?
5. Five copies: what is the fewest moves? Why not fewer?
6. Try six and seven copies. Is there any count that can never be cleared?
7. What does `recount` read again and again? How could one walk measure every value? Show `runs`, then step through it.
8. The last run has no new value after it. How does the walk close it?
9. Do you need the order at all? What could hold the counts after one pass?
10. How many rows do a value's copies fill, three to a row, and why can't any split use fewer moves? Show `thirds`, then step through it.
11. How do you write that rounding with whole-number division?
12. Would one move for each copy left over give the same total? Show `one-each`, then step through it.

## Traps

- **One move for each copy left over.** Two copies left over go together as one pair. Let them run `two-equal`, then step through the picture of the shortcut.
- **Pairs first.** Three copies are one triple, not a pair and a single copy. Let them run `triple`.
- **Missing the single copy.** Rounding up gives one move for one copy, but no move can take it. Let them run `two-distinct`.
- **Leaving the last run open.** In the sorted copy, the last run ends with the list. Ask what closes it. Let them run `two-equal`.

## Prerequisites

- Counting with a hash map.
- Sorting, and walking runs of equal values.
- Whole-number division, and rounding it up.
