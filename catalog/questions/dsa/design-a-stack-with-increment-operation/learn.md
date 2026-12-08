## Pattern

Record a change once, and settle it only when someone looks at the items it covers.

## Key insight

An increment covers a block of the bottom items. Instead of changing each one, store the amount once, at the top of that block, and let it reach the items under it when the item above is popped.

## Questions that lead there

1. Which items does an increment touch? Does each of them need the change right now?
2. If you store the change once, where should it go?
3. When can an item's stored change be read, and what must happen to it at that moment?
4. What does a pop have to do besides removing the top item?
5. How much work does each call cost once the changes are stored this way?

## Traps

- **Incrementing the top items.** The wrong end gets the amount. Let them run `bottom-not-top`.
- **Losing the amount on pop.** The items under the top miss what was meant for them. Let them run `pop-carries`.
- **Accepting pushes past the limit.** A full stack must ignore the push. Let them run `full-ignored-pushes`.
- **Popping an empty stack.** The answer is -1, not an error. Let them run `pop-empty`.

## Prerequisites

- A stack as a list, with push and pop at the end.
- Difference-style bookkeeping: storing a change once and reading it later.
- Classes with a constructor and methods.
