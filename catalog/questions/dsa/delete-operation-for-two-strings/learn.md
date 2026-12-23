## Pattern

Dynamic programming over two strings: a table with a cell for every pair of tails, one from each word, filled from the ends back to the start.

## Key insight

When the next letters match, keep both, because that is free and never loses. When they differ, one must go, so the answer is one step plus the smaller of the two answers left. What is left depends only on the two positions, not on how we got there. So solve each pair of positions once, shortest tails first.

## Questions that lead there

1. Show `question`. Which letter would you delete, and why is one step enough?
2. Read both words from the front. If the next letters match, could deleting one of them ever do better than keeping both?
3. If they differ, which two deletions are open to you? Can you tell yet which is right?
4. What if one word has run out and the other has letters left?
5. Show `both-ways`, then step through it. Before each step, ask which case the box is. At the end, ask what the two orange boxes have in common.
6. How many different pairs of positions are there for two words of 500 letters?
7. So what should one cell of a table hold, and which cells does it read when the letters match? When they differ?
8. In what order must the cells be filled, so each one is ready when it is needed?
9. Show `table`, then step through it. Before each step, ask which case it is and which cell the value comes from.
10. Which cell holds the answer, and why that one?

## Traps

- **Comparing letter counts.** Ask: "Do the letters have to stay in the same order?" Let them run `anagram-trap`.
- **Always deleting from the same word.** Ask what happens when the matching letter sits later in the second word. Let them run `greedy-trap`, then show the last step of the table picture.
- **Forgetting the letters left over.** Ask what happens when one word runs out. Let them run `one-letter-longer`.
- **Filling the table from the front.** Ask which cells must be ready before this one can be worked out. Let them run `abab-baba`.

## Prerequisites

- Strings, and reading a letter by its position.
- Two-dimensional arrays and two nested loops.
- Recursion, and turning a recursion into a table.
