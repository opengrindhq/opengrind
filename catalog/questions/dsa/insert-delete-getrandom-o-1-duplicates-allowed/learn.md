## Pattern

Two structures that each cover the other's weak operation, kept in step, where a value can appear more than once.

## Key insight

A list gives a random member in one step, because each copy has a position. Removing from the middle leaves a gap, but the last copy can fill it. A set of positions for each value says where each copy sits, so removing one copy of a value takes constant time, however many copies it has.

## Questions that lead there

1. Which of the three operations is hard with a plain list, and which is hard with a plain set?
2. If a value can be held several times, what should get_random treat as a single choice?
3. When you remove one copy from the middle, what does the list lose, and what can fill the gap?
4. Once a copy has moved, how would you find the other copies of its value again?
5. What should remove do when the value has two copies, and what should it do when it has none?

## Traps

- **Removing every copy at once.** A plain set does this, and it breaks the second remove. Let them run `twice-then-remove`.
- **Ignoring the copies when picking.** A pick over distinct values is not the pick the statement asks for. Let them run `skewed-draws`.
- **Searching a list on every call.** It works on small tests and fails on big ones. Let them run `scan-killer`.

## Prerequisites

- Hash maps and their average constant-time lookups.
- Sets, and adding and removing members in constant time.
- Choosing a random index into a list.
