## Scan every word at each row

Every square has rows of the same length as the words, so it is built one row at a time. Choose the first row from the list. Each later row must match the letters that its column already holds: the first letter of the second row must equal the second letter of the first row, and so on. Try each word that fits and recurse. When a square is full, record it, and back up to try the next choice.

The search is correct. But at every row it checks each word in the list, even though only a few of them can fit. With 1000 words that is about a thousand checks per row, and the number of partial squares grows quickly. At these limits the search still finishes on the large lists here, but every partial square pays for a full scan. The lookup below is the better habit, and it is the one to reach for first.

## Look rows up by prefix

The letters a row must start with are fixed by the rows above it, so the search only needs the words that start with those letters. File every word under each of its prefixes, from the empty string up to the whole word. Then a row's candidates are one lookup away.

On the first example, `words = ["ab", "ba", "aa", "bb"]`:

| First row | Second row must start with | Candidates | Squares |
|---|---|---|---|
| `ab` | `b` (second letter of `ab`) | `ba`, `bb` | 2 |
| `ba` | `a` | `ab`, `aa` | 2 |
| `aa` | `a` | `ab`, `aa` | 2 |
| `bb` | `b` | `ba`, `bb` | 2 |

Each first row gives two squares, so there are 8 in all.

Filing the words costs O(W * n^2) for W words of length n. Each square costs O(n^2) to build from its lookups, and the search never tries a word that cannot fit. The total is O(answers * n^2 + W * n^2) time, and O(W * n^2) space for the table.
