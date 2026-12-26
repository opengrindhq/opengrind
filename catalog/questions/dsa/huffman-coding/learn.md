## Pattern

Greedy with a min-heap: join the two lightest pieces, put the result back, and repeat.

## Key insight

A symbol costs its frequency once for every line above it in the code tree. So the two rarest symbols can always be the deepest pair, and once joined they act like one symbol.

## Questions that lead there

1. Show `question`. What does one extra bit cost for the symbol that appears 45 times? And for the one that appears 5 times?
2. Show the first tree of `code-paths`. How do you read a code from it? Why does nothing hang under a symbol?
3. Now show the second tree. What did the 45 gain, and what did the others pay?
4. Show the first tree of `swap`. Which pair is deepest? Which pair would you rather have there?
5. Trade the two pairs. Can the total ever go up? Now show the second tree.
6. Once the two rarest are a pair, can you treat them as one symbol? What would it weigh?
7. So what question is left after one join?
8. What would hand you the two lightest pieces and take a new one back, both quickly? Show `join-lightest`, then step through it.
9. At the third join, why is the 14 joined again so soon?
10. The tree is done. How do you get the codes out? Show `read-codes`, then step through it.

## Traps

- **Giving every symbol the same length.** Ask how many bits the most common symbol really needs. Let them run `skewed-four`.
- **Joining the two heaviest pieces.** Ask which pair ends up deepest in the tree. Let them run `three-skew`.
- **Sorting once and joining everything onto one growing piece.** Ask whether that piece is still one of the two lightest. Let them run `example-3`.
- **Reading the codes from the bottom up.** The digits come out reversed, and one code can then start another. Let them run `example-1`.

## Prerequisites

- Binary trees, and following a path from the root.
- Heaps, and what a min-heap gives you.
- Saying why a greedy choice is safe, at least informally.
