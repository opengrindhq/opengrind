## Pattern

Two lists that describe the same people, where the answer is one of them put in an order chosen by the other.

## Key insight

Each name and height belong together. Sorting has to move them as one unit, so the pair stays whole. When names repeat, a lookup by name loses which height belongs to which person.

## Questions that lead there

1. Which values belong together, and what happens to them when you reorder one list?
2. If you sorted the heights alone, what would the names be paired with?
3. Can you reorder a list of pairs instead of two separate lists?
4. Which part of each pair decides its place in the order?
5. What does a lookup by name do when two people share a name?

## Traps

- **Sorting the lists apart.** Ask: "After the sort, which name is next to which height?" Let them run `shuffled-small`.
- **Keying by name.** Ask what happens to the first person when a second person has the same name. Let them run `repeated-names-swap`.

## Prerequisites

- Sorting a list with a key or a comparison.
- Keeping related values together, such as pairs or records.
