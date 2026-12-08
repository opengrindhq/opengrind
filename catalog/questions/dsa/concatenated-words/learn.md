## Pattern

Dynamic programming over the positions of each word, where the pieces are looked up in a prefix tree of the shorter words.

## Key insight

A built word is always made of shorter words. So if the words are handled from shortest to longest, every piece is already known when a word is checked. For each word, mark the positions that can be reached by whole pieces. The word is built if its last position is reached. Walking the prefix tree from each reached position finds every piece that starts there, in at most 30 steps.

## Questions that lead there

1. What must be true of the first piece of a built word?
2. Once the first piece is known, what is left to check?
3. Why does it help to handle the shortest words first?
4. For a word of length n, which positions could a piece end at?
5. If you know which positions are reachable, how do you find the last one quickly?
6. Why must the word not count as a piece of itself?

## Traps

- **Taking the longest piece first.** Ask what happens when the longest prefix leaves a leftover that is not a word. Let them run `greedy-prefix-trap`.
- **Stopping at two pieces.** Ask whether a word can need three or more pieces. Let them run `three-pieces`.
- **Counting a word as its own piece.** Ask what a single word of length two would do to the check. Let them run `word-not-own-piece`.

## Prerequisites

- Prefix trees, and walking one letter at a time.
- Dynamic programming over positions in a string.
