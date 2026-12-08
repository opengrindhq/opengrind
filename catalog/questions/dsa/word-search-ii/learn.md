## Pattern

Search for many words at once by sharing the walk over the board along their common beginnings.

## Key insight

Walking the board once for each word repeats the same steps. Words that begin the same way can share one walk. Put the words in a tree keyed by letters, then walk the board and the tree together. A branch that no word continues is dropped at once, so the search only follows paths that can still spell something.

## Questions that lead there

1. How many times would you walk the board if you searched once per word? What repeats?
2. Which words start the same way? What could one walk tell you about all of them?
3. After a walk spells a letter, which words could still follow it?
4. A word can be the start of a longer one. What should happen when you reach the end of a word but more letters are still possible?
5. Can a path reuse a cell? What must happen to a cell when the walk leaves it?

## Traps

- **Reusing a cell.** A path may not step back onto a cell it already used. Let them run `reuse-cell`.
- **Stopping at a word.** The path has to go on, because a longer word can start with it. Let them run `prefix-words`.
- **Recording a word once per path.** One word can be spelled by many paths. Let them run `repeated-paths`.
- **Leaving cells marked.** A cell must be free again after the walk returns from it. Let them run `stale-marks`.
- **Stepping diagonally.** Only shared edges count as neighbours. Let them run `diagonal-pair`.

## Prerequisites

- Depth-first search with marks that are undone on the way back.
- Trees whose edges are letters, and how a word is read from the root to a node.
- Grids as graphs with four neighbours per cell.
