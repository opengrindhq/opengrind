## Pattern

Fix the middle position, then count the picks on each side with prefix and suffix counts instead of listing them.

## Key insight

Only the number of copies of the middle value matters. Three or more always win and one never does. Two win only when the other three picks are all different, so count all pairs and take away the equal ones.

## Questions that lead there

1. Show `question`. Why does the first choice count and the second one not?
2. How would you find the answer with no cleverness at all? Show `every-choice`, then step through it.
3. How many choices of five is that for 1,000 numbers?
4. Every choice has one middle pick. If you fix its position, where do the other four come from?
5. Say the middle value appears only once among the five. Can it win? Show `copies` up to the tinted copies.
6. What if it appears three times? What could the last two picks do to stop it?
7. And with exactly two copies, what must be true of the other three picks? Show the rest of `copies`.
8. Say the second copy and a 1 come from the left. Which pairs on the right are allowed? Show `two-copies` stage by stage.
9. How do you get that number from counts alone, without listing the pairs?
10. Show `each-middle`, then step through it. Ask for the wins before each step.

## Traps

- **Counting a tie as a win.** Ask: "Both values appear twice. Which one is the mode?" Let them run `tie-trap`.
- **Forgetting the equal pair.** They keep both last picks away from the value beside the second copy, but let those two be equal. `tie-trap` catches it: the two 3s tie with the two 2s.
- **Forgetting that a value can come back on the other side.** They make the last two picks differ from each other only. `example-2` catches it: the 1 on the left meets the 1 at the end.
- **Taking the second copy from one side only.** Ask where else it could stand. `example-4` catches it.
- **A total in 32 bits.** `all-same-largest` catches it, as the total passes 8 trillion before the modulo.

## Prerequisites

- Counting how often each value appears.
- The number of ways to pick two of `k` things, `k × (k - 1) / 2`.
