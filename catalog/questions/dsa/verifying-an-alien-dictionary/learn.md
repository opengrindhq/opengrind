## Pattern

Turn each letter into its place in the custom order, then compare neighbouring words the usual way.

## Key insight

Once every letter is a number, sorted words follow the usual rules. Find where two neighbours first differ. If they never differ, the pair is out of order only when the first word is the longer one. Sorted order is transitive, so checking neighbours is enough.

## Questions that lead there

1. For two neighbouring words, where do they first differ?
2. Which of those two letters comes first in the custom order? How can you find that without searching the order every time?
3. What if one word ends before any difference shows up?
4. Do you need to compare words that are not next to each other?

## Traps

- **Treating a prefix as out of order.** Ask: "If the shorter word comes first, is the list still sorted?" Let them run `prefix-first`.
- **Using the usual alphabet.** Ask: "Which letter comes first in this alphabet?" Let them run `reversed-alphabet`.
- **Looking only at first letters.** Ask: "What if the first letters match?" Let them run `first-letter-trap`.

## Prerequisites

- Comparing strings letter by letter.
- A lookup table from each letter to a number.
