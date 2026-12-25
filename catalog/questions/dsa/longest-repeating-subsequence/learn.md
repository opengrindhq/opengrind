## Pattern

Dynamic programming over two prefixes of the same text: a table with a cell for every pair of beginnings, one for each copy.

## Key insight

Read the two copies as a common subsequence of the text with itself. One rule is added: a letter can't match itself at the same index. So equal letters at two different indexes add one to the cell up and to the left. Everything else, the diagonal included, takes the larger of the cell above and the cell to the left.

## Questions that lead there

1. Show `question`. Which string can you read from this text twice? Which indexes does each copy use?
2. Give each copy its own place in the text. What can happen next at each step?
3. Show `every-choice`, then step through it. Why is there no "both" line when both copies are at one index?
4. Which box came up twice? What happens to that repeated work as the text gets longer?
5. How many different pairs of places are there in all? So what should we write down?
6. Look at the last letter each copy may use. When can both copies end there, and what does that add?
7. When they can't, what are the two smaller questions left?
8. Show `table`, then step through it. Before each step, ask which case it is and which cell the value comes from.
9. What do the orange cells have in common? The last cell is one of them too, though it ends up green as the answer. Why is it always on that line of cells?

## Traps

- **Matching a letter with itself.** Ask: "What stops both copies from simply being the whole text?" Let them run `two-same`, then `five-same`.
- **Leaving the diagonal at zero.** A letter that can't be matched can still be dropped, so the cell takes its larger neighbour. Ask what the last cell should say. Let them run `example-1`.
- **Using each index only once.** Ask whether one index may be the first letter of one copy and the second letter of the other. Let them run `example-1`.
- **Counting spare letters.** Ask: "Do both copies need their letters in the same order?" Let them run `counting-trap`.
- **Looking only for repeated pieces.** Ask: "Do the letters of one copy have to sit side by side?" Let them run `gapped-repeat`.

## Prerequisites

- Strings and their letters, and reading them by index.
- Subsequences: keeping the order while skipping letters.
- Two nested loops, and a table built row by row.
