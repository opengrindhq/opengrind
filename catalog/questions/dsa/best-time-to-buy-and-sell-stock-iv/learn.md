## Pattern

Walk the days once and keep a small table of best results, one row for each number of trades used so far.

## Key insight

Two plans that have used the same number of trades and are in the same state (holding a share or not) can be compared directly. Only the better one can lead to the best final answer, so the other can be dropped.

## Questions that lead there

1. How many plans are there if you try every set of trades? What happens to that count as the days grow?
2. Suppose you have finished exactly two trades by day 4. What do you still need to know about that plan on day 5?
3. Can two plans with the same trades done and the same stock in hand differ in a way that matters later?
4. So for each trade count and each holding state, what single number must you keep?
5. How do the numbers for day 5 come from the numbers for day 4?
6. Once you reach the last day, where is the answer?

## Traps

- **Ignoring the limit.** Ask: "How many trades does this plan make when k is 1?" Let them run `single-trade-trap`.
- **Off by one on k.** Ask: "If k is 2, is one trade ever enough?" Let them run `two-trade-trap`.
- **A free first buy.** Ask: "With a single day of prices, what can you earn?" If the holding value starts at zero, the answer is wrong. Let them run `one-day`.
- **Taking the biggest rises.** Ask whether two big rises that sit next to each other can be worth less than one long trade. Let them run `split-rise-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Filling a table from smaller answers to bigger ones.
