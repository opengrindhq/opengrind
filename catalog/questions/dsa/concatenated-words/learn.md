## Pattern

Dynamic programming over the positions of each word, where the pieces are looked up in a prefix tree of the shorter words.

## Key insight

Every piece of a built word is shorter than it. So take the words from shortest to longest, and every piece is known when a word is checked. For one word, mark which prefixes can be cut, starting with true for no letters. From each true box, one walk down the tree finds every piece that starts there. The word is built when its last box is true.

## Questions that lead there

1. Show `question`. Which word here is built? Can a word be its own piece, and can it use a piece twice?
2. Would you always cut off the longest listed word first? What happens to abcd with the words ab, abc and cd?
3. If you try every first piece, what question is left about the rest of the word?
4. Show `splits`, then step through it. Which leftovers are asked about more than once?
5. Does the answer for the first few letters depend on what comes after them? What could you keep?
6. How long can a piece of a word be? So in what order would you check the words?
7. Show `boxes`, then step through it. Why does a word join the set only after its own check?
8. For abcd, why is box 4 true when d alone is not a word?
9. Several pieces can start at the same place. What letters do they share, and how could you read those once?
10. Show `walk`, then step through it. When does a walk stop early, and why is that safe?
11. Why can a false box be skipped? Why is a box final when you reach it?
12. How many walks can one word start, and how long is each?

## Traps

- **Taking the longest piece first.** Ask: "What does abc leave behind in abcd, and can that choice be undone?" Let them run `greedy-prefix-trap`.
- **Stopping at two pieces.** Ask: "Does any single cut of redfishblue leave two listed words when redfish isn't listed?" Let them run `three-pieces`.
- **Counting a word as its own piece.** Ask: "Is zz in the set or tree while zz is being checked?" Let them run `word-not-own-piece`.
- **Searching with no memory.** Ask: "How many ways can 29 a's be cut before the b fails them all?" Let them run `large-deep-no-answer`.

## Prerequisites

- Positions and substrings in a string.
- A function that calls itself on a smaller part of its input.
- A prefix tree, walked one letter at a time.
