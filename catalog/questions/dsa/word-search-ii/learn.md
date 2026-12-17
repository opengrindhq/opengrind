## Pattern

Search for many words in one walk: follow a trie of the words while a depth-first search walks the board.

## Key insight

Words that start alike can share one walk. A trie shows which letters may come next, so the walk turns back the moment no word goes on that way.

## Questions that lead there

1. Show `question`. How would you look for just one of these words?
2. What has to happen to a cell while a walk is using it, and when the walk leaves it?
3. Now do it for every word, one at a time. Show `each-word`, then step through it. What gets walked again?
4. How many starts is that for 30,000 words on a 12 by 12 board?
5. If you walked for all the words at once, what would you need to know after each letter?
6. How could you store the words so that answer is easy to read? Show `build`, then step through it. Which letters cost nothing to add?
7. You stand on the `p` of the board and the `p` of the trie. Which neighbours are worth a step? Show `walk` up to its first crossed-out cell. What else did that turn rule out?
8. Step on until `pi` is found. Should the walk stop here? Why take the word off the trie?
9. Step through the rest of `walk`. Why does `pip` never get found? Why is one look enough at each later start?
10. Could a word on the board ever be missed?

## Traps

- **Using a cell twice.** Ask: "The walk has just left this cell. Can it step back?" Let them run `reuse-cell`.
- **Stopping at a found word.** A longer word can start with it. Let them run `prefix-words`.
- **Reporting a word twice.** Several paths can spell one word. Let them run `repeated-paths`.
- **Leaving cells marked.** A cell must be free again once the walk leaves it. Let them run `stale-marks`.
- **Stepping diagonally.** Only cells that share a side are neighbours. Let them run `diagonal-pair`.

## Prerequisites

- Depth-first search on a grid, with marks that are undone on the way back.
- Trees, and reading a word along the path from the root.
- Maps from a key to a value, to hold the letters that come next.
