## Pattern

Solve every smaller piece of the string first, then use those answers for the bigger pieces.

## Key insight

For a piece of the string, the end letters decide the next step. If they match, they add 2 to the best palindrome inside. If they do not, one of them is dropped, and the better of the two smaller pieces is the answer. Each piece only needs the answers for pieces just inside it, so the work fills a table from short pieces to long ones.

## Questions that lead there

1. Think of the simplest piece, a single letter. What is the longest palindrome in it?
2. Take two letters. When are both kept, and what is the answer when they differ?
3. For a longer piece with matching ends, what do the ends add to the piece inside them?
4. When the ends differ, which letters can you keep? Can you keep both?
5. In what order must the pieces be filled, so that each one can read the answers it needs?

## Traps

- **Moving one end only.** When the ends differ, dropping just one end and walking in can lose a pair that appears later. Let them run `greedy-trap`.
- **Neighbours only.** A palindrome may skip letters. Searching only runs of neighbouring letters finds a much shorter answer. Let them run `substring-trap`.
- **A single letter.** A piece of one letter is a palindrome of length 1, not 0. Let them run `single-letter`.

## Prerequisites

- Two-dimensional arrays, filled row by row.
- Recursion on smaller pieces, and why it can be turned into a table.
- The idea of a palindrome: a string that reads the same both ways.
