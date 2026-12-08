## Pattern

Count the letters, then pass a surplus along one step at a time, from the smallest letter to the largest.

## Key insight

Adjacent swaps can arrange a in any order, so only how many copies of each letter there are matters. A surplus of one letter can only leave by rising in bunches of k, and it lands on the next letter, where it counts as a copy again.

## Questions that lead there

1. If you could swap any two neighbours as often as you like, does the order of a matter at all?
2. So what is left to compare? Which numbers would you compare?
3. Go through the letters from a to z. What happens to the copies you have more of than b needs?
4. Can one copy rise alone? What does that say about the surplus?
5. Where does a copy go after it rises? Can it rise again?

## Traps

- **Forgetting raised copies.** Ask where the copies you raised from a end up. Let them run `no-carry-trap`.
- **Not checking the bunch size.** Ask whether one leftover copy can rise on its own. Let them run `bunch-trap`.
- **Raised copies rising again.** Ask whether a copy that rose from a to b can rise once more. Let them run `carry-chain`.
- **Letters going down.** Ask whether a z can ever become an a. Let them run `single-down`.

## Prerequisites

- Counting items with a fixed array or a map.
- Reasoning about a greedy choice in one pass.
