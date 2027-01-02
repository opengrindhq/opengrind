## Pattern

Dynamic programming over a total, where each choice can be used again (an unbounded knapsack). Find the most digits for every total first. Then build the answer from the left, largest digit first.

## Key insight

No digit is 0, so a longer number is always larger. The length comes first, and the digits only matter between numbers of that length. The most digits for a total is one more than the most digits for what the last digit leaves.

## Questions that lead there

1. Show `question`. May a digit be used twice? Must the whole target be spent?
2. Which digit would you paint first, and why? Show `greedy` and step through it. What did the 9 use up?
3. Take two numbers of different lengths with no 0 in them. Which is larger? Does it matter which digits they use?
4. So what should we find first: the digits, or how many there are?
5. Say the last digit painted is a 7, which costs 2. The target is 7. What is left to spend, and what do we need to know about it?
6. Show `most` and step through it. Before each step, ask which boxes the new box looks back at, and why they are ready.
7. Stop at box 1. Why does it hold -1 and not 0? At box 3, what would go wrong if a 7 came last?
8. We know the length is 3. Two numbers both have 3 digits. Which place decides between them?
9. Show `rebuild` and step through it. At the second step, 8 fits. Why is it crossed out?
10. What should the code return when the target's own box is impossible?

## Traps

- **Painting the biggest digit that fits first.** Ask: "How many digits could those units have paid for?" Let them run `cheap-ones-trap`, where it gives 922 and not 22222.
- **Leaving units unspent.** The costs must add up to exactly the target. Let them run `example-1`, where the biggest digit first gives 88 and one unit is left.
- **Leaving impossible totals at 0.** Ask: "Is there a number that costs exactly this?" Let them run `example-3`. The target looks possible, and the code never returns `"0"`.
- **Painting the smallest digit that works.** Two digits can cost the same. Let them run `equal-units`, where the answer is 9999 and not 1111.
- **Keeping the answer as an integer.** It can have 5,000 digits. Let them run `wide-costs`.

## Prerequisites

- Filling a list from left to right using earlier entries.
- Comparing two numbers of the same length, digit by digit from the left.
- Finding a small example where always picking the biggest fails.
