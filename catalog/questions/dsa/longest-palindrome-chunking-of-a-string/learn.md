## Pattern

Greedy matching from both ends: cut the shortest equal pieces, then repeat on the middle.

## Key insight

Any longer match begins and ends with the shortest one, and the two copies don't overlap. So the longer piece can always be cut further, and the shortest match never gives fewer pieces.

## Questions that lead there

1. Show `question`. Which pieces have to be equal, and which one is free?
2. In `ababxabab`, can a one-letter piece go at both ends? Which lengths can?
3. Say you cut two equal ends. What question is left for the middle?
4. With no cleverness, how would you be sure to find the most pieces? Show `every-cut`, then step through it.
5. Which text was solved twice? What happens to the number of calls when every letter is the same?
6. Show `longer-match` up to the long pieces. What does each long piece begin with, and what does it end with?
7. Now show the shorter match inside. What could you do with each long piece?
8. Could the two short copies inside a longer match ever overlap? What would the shared letters be?
9. So which match should you cut first? Show `shortest-first`, then step through it.
10. What do you count when letters are left and nothing matches? And when nothing is left?

## Traps

- **Cutting the longest match first.** It gives 3 pieces on `example-4`, where 5 are possible. Let them run `longest-first-trap` too.
- **Forgetting the middle piece.** When no length matches, the letters left are one more piece. Let them run `example-1`: without it the count is 2.
- **Counting an empty middle.** Adding one at the end every time gives 3 on `pair-of-a`.
- **Letting the ends run past the middle.** The whole text then matches itself. Let them run `two-letters`: it returns 2 instead of 1.
- **Comparing the last piece backwards.** Pieces are compared letter for letter in reading order. Checking one against the reverse of the other gives 1 on `example-1`.

## Prerequisites

- Taking a slice of a string and comparing two slices.
- Two indexes that move toward each other.
- A simple recursive function.
