## Pattern

One pass over a list, with a test on one chosen part of each item.

## Key insight

The rule names a single field, and that field has a fixed place in every item. Translating the rule into that place turns each check into one comparison. The rule only needs to be read once.

## Questions that lead there

1. Each item has three fields. Which one does the rule look at?
2. Is the place of that field the same for every item?
3. Could you translate the key into a place before you start the loop?
4. If one item matches, do the others still need checking?
5. What should the answer be when nothing matches?

## Traps

- **Matching any field.** Ask: "Does the rule look at every field, or only the one it names?" Let them run `any-field-trap`.
- **Stopping at the first match.** Ask what the count is when three items match. Let them run `first-match-trap`.
- **Equal values in one field.** Ask whether two identical items should each count. Let them run `twin-items`.

## Prerequisites

- Lists of lists, and reading an entry by its position.
- Counting matches in a single pass.
- Using a small table to turn a name into a position.
