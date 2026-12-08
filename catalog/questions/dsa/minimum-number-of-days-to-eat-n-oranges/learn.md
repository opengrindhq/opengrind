## Pattern

Each pile size has one best answer, and it is one day plus the best answer among the piles it can turn into. Many paths reach the same pile, so the work is about remembering what you have already solved.

## Key insight

From a pile, halving and cutting to a third are the only moves worth making after the leftover oranges are gone. So the piles that come up are n divided by products of 2s and 3s, and there are only a few hundred of them.

## Questions that lead there

1. For a pile of 9, which first move is best? Count the days for each option.
2. Does the best answer for a pile depend on anything except its size?
3. Eating one orange at a time always works. What is wrong with doing that for a pile of 2 billion?
4. If a pile is not a multiple of 3, how many oranges must go before the two-thirds bite is possible?
5. Starting from n, which piles can you reach by halving and cutting to a third? How many can there be?
6. What could you store so that no pile is worked out twice?

## Traps

- **Always taking the biggest bite.** Ask: "For a pile of 20, is halving always the best first move?" Let them run `twenty-oranges`.
- **Leaving out the two-thirds move.** Ask: "What can a pile of 9 do in one day?" Let them run `nine-oranges`.

## Prerequisites

- Recursion, and the idea of remembering an answer so it is not recomputed.
- Integer division and remainders.
- Recognising when the same smaller problem comes up again and again.
