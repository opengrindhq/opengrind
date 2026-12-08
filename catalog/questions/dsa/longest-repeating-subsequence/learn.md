## Pattern

Two pointers that walk through the same text, one for each copy, with a table of answers for every pair of positions.

## Key insight

The two copies are a common subsequence of the text with itself. The only extra rule is that a letter cannot be matched with itself at the same index. So a match on the diagonal of the table gets no credit, and every other match counts.

## Questions that lead there

1. If each copy could use any letter, what would the answer be for `AAAA`?
2. Which pairs of positions in the two copies are not allowed to match?
3. Suppose you know the answer for shorter prefixes of both copies. How can you build the answer for longer prefixes?
4. When both pointers are on equal letters at different indexes, what does a match add?
5. What should a cell on the diagonal take, and why?

## Traps

- **Counting spare letters.** Ask: "Do both copies need their letters in the same order?" Let them run `counting-trap`.
- **Looking only at repeated pieces.** Ask: "Must the two copies sit next to each other?" Let them run `gapped-repeat`.
- **Matching a letter with itself.** Ask: "What if both copies use the same index for a letter?" Let them run `five-same`.

## Prerequisites

- Two-dimensional tables built from smaller cells.
- Subsequences: keeping order while skipping letters.
- Working through a small example by hand before writing code.
