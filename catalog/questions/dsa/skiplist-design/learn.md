## Pattern

A sorted collection with add, search and remove, where walking a single sorted list is too slow for large inputs.

## Key insight

Stack several sorted lists on top of each other. Every value sits in the bottom list, and some values also sit in the lists above it. Each value picks its height at random when it is added, so about half the values reach each list up. A search starts at the top, moves right while the next value is still below the target, and drops down a list when it cannot move. Since most values are skipped on the way, a walk takes about log n steps on average.

## Questions that lead there

1. If every value sits in one sorted linked list, how many steps does a search take for a value near the end?
2. Could a search jump past several values at once? What would a jump need to hold?
3. Suppose some values also hold a link that reaches several values ahead. Which values should hold one, and how far should it reach?
4. Rebalancing after every add would be costly. Could a value decide on its own how many lists it joins?
5. If about half of the values on one list also joined the next list up, how many values would remain two lists above the bottom one, compared with the bottom list?
6. An add or an erase must relink a value in every list it sits in. What must the walk remember on each list?
7. Where does a walk end up on each list, and what does that tell you about where a new value goes?

## Traps

- **Keeping values in a set.** The candidate stores each number once, so a repeated add disappears on the first erase. Ask: after adding the same number twice and removing it once, is it still in the collection? Let them run `duplicate-trap`.
- **Erase that reports true for nothing.** The candidate returns true even when the value was never added. Ask what erase should say when there is nothing to remove. Let them run `empty-searches`.
- **A table sized too small.** The candidate sizes an array for small values and fails near the top of the range. Ask what the largest allowed value is. Let them run `value-limits`.

## Prerequisites

- Linked lists and relinking nodes in place.
- Binary search as a picture of why skipping ahead saves work.
- A coin-flip intuition for why random heights keep the lists balanced on average.
