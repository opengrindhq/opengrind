## Pattern

Dynamic programming along a row: swap or leave the newest pair, building on the best gains for the values before it.

## Key insight

Swapping two neighbours changes the score by the left value minus the right one, and nothing else. So the newest pair is either left, and the gain stays as it was, or swapped, and its change goes on top of the best gain from two values back.

## Questions that lead there

1. Show `question`. What is the score with no swaps?
2. Swap two neighbours. Which values count a different number of times now? Show `one-swap`. So by how much does the score change?
3. When does a swap help?
4. Would you go from the left and swap every pair that helps? Show `first-drop`, then step through it. What did the first swap use up?
5. If no pair is safe to swap, what are the two choices at each value? Which values are still to decide after each choice?
6. Show `choices`, then step through it. At each box, what does swapping give, and what does leaving give? Which two boxes ask the same question?
7. Does the answer for those values depend on how you got there? So how often should you work it out?
8. Now bring in the values from the left, one at a time. If you leave the newest pair, what is the largest gain? If you swap it, which earlier gain can you add to?
9. Show `fill`, then step through it. Before each step, ask what the two arrows will bring and which one wins.
10. What is the last thing to add to get the score? Which boxes are never read again?

## Traps

- **Swapping every helpful pair from the left.** Ask: "Who else needed that value?" Let them run `greedy-trap`.
- **Taking the biggest gain first.** Ask what the pairs on both sides of it gain together. Let them run `middle-biggest`.
- **Adding up every drop.** Pairs that share a value can't both be swapped. Let them run `falling-run`, where that gives 61 and the answer is 59.
- **Subtracting the wrong way round.** Ask which of the two values ends up counting more. Let them run `rising-run`, where no swap helps.
- **A 32-bit total in C++ or Java.** Ask how large the score can get with 100,000 values. Let them run `random-large`.

## Prerequisites

- Recursion that tries both choices and keeps the better.
- Filling a list from left to right using earlier entries.
