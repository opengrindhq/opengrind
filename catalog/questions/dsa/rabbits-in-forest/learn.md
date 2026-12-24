## Pattern

Counting how many items share a value, then splitting each count into groups of a known size.

## Key insight

A rabbit that says `a` belongs to a colour of exactly `a + 1` rabbits. Only rabbits with the same reply can share a colour, so each reply is settled on its own. Its rabbits fill one colour after another, and the last colour counts whole even when only some of its rabbits were asked.

## Questions that lead there

1. Show `question`. One rabbit says 2. How many rabbits have its colour, counting itself?
2. Can a rabbit that says 2 and a rabbit that says 3 have the same colour? Why not?
3. Four rabbits all say 2. Can they all share one colour?
4. So how many colours do those four need, and how many rabbits is that? Who are the ones we never asked?
5. If equal replies stood side by side, how would you add up the forest? Show `runs`, then step through it.
6. Why can't fewer colours do?
7. Did the order of the replies matter, or only how many of each there were? Show `tally`, then step through it.
8. How do you get from a count to its number of colours? Show `round-up`, then step through it.
9. How do you write that rounding with whole-number division?

## Traps

- **One colour per reply.** A reply given more times than a colour has room for needs a second colour. Ask where the third rabbit goes. Let them run `trap-group-once`.
- **Rounding down.** A colour with only some of its rabbits asked still exists. Let them run `trap-partial-group`.
- **Counting only the asked rabbits.** Ask how many rabbits must exist when one rabbit says 7. Let them run `typical-single`.
- **Using the reply as the size of the colour.** The rabbit left itself out. Ask what the size is for a reply of 0. Let them run `zero-only`.

## Prerequisites

- Counting with a hash map.
- Whole-number division, and rounding it up.
- Showing that a number is the fewest: nothing smaller fits, and this much is enough.
