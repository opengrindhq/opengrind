## Pattern

Build the largest answer one bit at a time, from the top, with a quick price that says whether each bit is affordable.

## Key insight

For a fixed set of bits, each capacity has its own cheapest raise, so the cheapest group is just the smallest costs. A high bit is worth more than all the bits below it, so testing the bits from the top settles each one for good.

## Questions that lead there

1. Show `question`. If the AND of the rows you choose has the 4, what must be true of each of those rows?
2. We have to choose a group and split a budget. Why is it hard to do either one first?
3. Suppose I hand you a target, say 6, and every chosen capacity must have its bits. Can you price each capacity without looking at the others?
4. What is the smallest number above 5 that has every bit of 6? Is it 5 with the missing bit added?
5. When a number grows, look at the leftmost place that changes. What was it before, and what is it after? Show `cheapest-raise`, then step through the first raise of target 7.
6. Why can't a red place be the one that turns on? And why copy the target to the right of it?
7. You have a cost for each capacity. Which ones do you choose for this target? Step on to the total.
8. Where should counting down start, and when can it stop? Show `every-target`, then step through it.
9. The group for target 7 leaves out the 8. Why?
10. How many targets could that be when capacities and the budget go up to a billion?
11. Which is worth more: the 8, or the 4, the 2 and the 1 together? So which bit should we settle first?
12. Target 8 failed. Why don't we have to price 9 to 15? Show `one-test-per-bit`, then step through it.

## Traps

- **Adding the missing bits.** 5 with the bits of 6 added is 7, but 6 is closer. Let them run `example-2`: the code returns 5, not 6.
- **Comparing sizes, not bits.** Treating every capacity at or above the target as free ignores bits it lacks. Let them run `example-1`: the code returns 6, not 4.
- **Choosing the largest capacities first.** The cheapest group depends on the bits. Let them run `example-4`: the code returns 4, not 6.
- **Writing the raises into the list and keeping the full budget.** The budget is then spent more than once. Let them run `example-2`: the code returns 7, not 6.
- **Checking each raise against the budget by itself.** All the raises share one budget. Let them run `two-raises`: the code returns 5, not 3.
- **Starting one bit too low.** Capacity plus budget can reach 2 billion, so bit 30 is needed. Let them start from bit 29 and run `one-huge-raise`: the code returns 1073741823, not 2000000000.
- **Adding costs in a 32-bit integer.** Three raises to 2^30 wrap round to a negative total, which looks affordable. Let them run `all-zero`: the code returns 1431655765, not 0.

## Prerequisites

- Bitwise AND and shifts, and reading a number in binary.
- Sorting a list and adding up its smallest items.
- Saying why a choice made early never has to be undone.
