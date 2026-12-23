## Pattern

Dynamic programming over positions with two facts for each one: a length and a count. A Fenwick tree over the values then finds the best earlier facts quickly.

## Key insight

Every increasing subsequence ends somewhere. For each number, keep the longest length that ends there and how many ways reach it. It extends the longest among the earlier, smaller numbers. When several tie, each leads to different subsequences, so their ways add up.

## Questions that lead there

1. Show `question`. How long is the longest increasing subsequence? Can you find a second one of that length?
2. If you checked every choice of positions, how many choices would 2,000 numbers give?
3. Every subsequence ends at some number. Which earlier numbers can come just before a given one?
4. Is the longest length ending at each number enough to count them? What else must you keep?
5. Two earlier numbers tie for the longest length. What happens to their ways? What about one with a shorter length?
6. Show `length-and-ways`, then step through it. Before each step, ask for the new length and ways. Why does the second 6 get no help from the first?
7. The longest length can appear under several numbers. How do you get the answer?
8. What does each number ask about the numbers before it? If the facts were stored by value, which stretch would it read?
9. Show `blocks` one stage at a time. Which blocks make up ranks 1 to 3? Which ones change at rank 5?
10. Show `counts-in-blocks`, then step through it. Before each step, ask what the blue blocks give. When 9 arrives, why are both blue blocks added? When 7 arrives, why is only one used?

## Traps

- **Keeping only one earlier number when lengths tie.** Ask whether the other one leads to a valid subsequence too. Show lost-tie and step through it. Let them run `tie-trap`.
- **Treating equal numbers as increasing.** Ask what three 7s should give. Let them run `equal-run`.
- **Returning the ways at one end only.** Ask where the longest length appears. Let them run `falling-run`.

## Prerequisites

- What a subsequence is, and how it differs from a stretch of neighbours.
- Lists and nested loops.
- For the last approach: sorting, and writing a number as a sum of powers of two.
