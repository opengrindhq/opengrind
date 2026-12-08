## Pattern

Split the question into smaller questions about pieces of the strings, and keep each answer for reuse.

## Key insight

Two strings match exactly when some cut of one splits it into two pieces that match two pieces of the other, kept in order or swapped. Each piece is a smaller question of the same kind. The same pieces come up through many cuts, so each answer is worth storing.

## Questions that lead there

1. Before any cutting, what must be true of the letters?
2. Take one cut of the first string. What must the two pieces of the second string be, in either order?
3. Each piece is a smaller version of the question. How would you name one piece?
4. Roughly how many different pieces can there be?
5. What do you store, and what do you check before you recurse?

## Traps

- **Comparing only letters.** Ask: "Same letters, same length. Does the order of the pieces come for free?" Let them run `anagram-trap`.
- **Trying only the kept order.** Ask: "What happens to the two halves when a scramble swaps them?" Let them run `rotate-two`.

## Prerequisites

- Recursion on pieces of a string.
- Storing answers so each is computed once.
