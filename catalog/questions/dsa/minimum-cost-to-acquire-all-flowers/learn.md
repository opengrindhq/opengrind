## Pattern

Sort, then cover in one pass. Each purchase covers a fixed window of types, so buy at the earliest type still uncovered.

## Key insight

The smallest uncovered flower forces a purchase at or just below its type. Buying at its own type reaches furthest up, so that choice is always safe. Then skip everything that purchase frees.

## Questions that lead there

1. If you read the flowers in the order given, what goes wrong when you buy a large type early?
2. What would the list look like if it were sorted? Which flower would you look at first?
3. Which purchases could free that first flower?
4. Among those choices, which one reaches furthest up?
5. After buying it, which flowers no longer need your attention?
6. What do you do with the rest?

## Traps

- **Reading in input order.** Ask: "Does buying the 5 first help with the 1 that follows?" Let them run `unsorted-trap`.
- **Counting distinct types.** Ask: "What does one purchase free besides its own type?" Let them run `repeat-types-trap`.
- **A reach of three.** Ask exactly which types a purchase at zero frees. Let them run `four-apart-trap`.

## Prerequisites

- Sorting a list and walking it in order.
- Saying why a choice is safe, at least informally.
