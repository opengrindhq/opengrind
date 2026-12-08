## Pattern

Build a grid one row at a time, where every new row is pinned by the columns above it, and the candidates for each row come from a lookup on letters.

## Key insight

Row k of a square has to read the same as column k. So its first k letters are already decided by the rows above. Once you index the words by their prefixes, each row's candidates come straight from that index, and the search never wastes a check on a word that cannot fit.

## Questions that lead there

1. Once the first row is chosen, what can you say about the second row?
2. In general, which letters of row k are already decided when you reach it?
3. If you check every word for every row, how many checks is that for a thousand words?
4. Which words can actually fit a row, given only those decided letters?
5. How could you find those words directly, instead of scanning the list?

## Traps

- **Checking only the first letter.** Ask what the third row's column reads once two rows are placed. Let them run `first-letter-only`.
- **Using each word once.** Ask whether a row may copy a word already used above it. Let them run `reuse-same-word`.

## Prerequisites

- Recursion and backtracking: trying a choice, going deeper, and undoing the choice.
- Prefixes of strings, and a map from a key to a list of values.
