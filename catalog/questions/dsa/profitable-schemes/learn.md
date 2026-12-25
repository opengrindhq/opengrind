## Pattern

0/1 knapsack, counting sets: dynamic programming over the members used and the profit reached, with each crime used at most once.

## Key insight

Which crimes are in a set doesn't matter later. Only its two totals do: the members it needs and the profit it earns. Profit above the target is no better than reaching it, so the profit stops at the target. Keep a count for every pair of totals. A new crime is left out, which keeps the old count, or taken, which reads the count for the members and profit still needed. Fill the rows from many members to few.

## Questions that lead there

1. Show `question`. What two things must a set of crimes satisfy to be a scheme?
2. How would you count the schemes with no cleverness at all? Show `every-set`, then step through it.
3. Each new crime doubles the number of sets. What does that mean for 100 crimes?
4. Look at the orange box. Two sets share it. Could any later crime treat them differently? So what is worth remembering about a set?
5. One set earned 4, and the target is 3. Is that any better than earning 3? So how many columns do we need?
6. Show `counts` at its start. What does one box mean, and why does column 0 say 1 in every row?
7. Add one crime. What two kinds of set can a box hold now? Which row has the ones that take the crime?
8. Step through `counts`. Before each step, ask which row will be read and how far it moves right. What happens when the crime earns more than the column asks for?
9. Why are the rows filled from many members to few? Let them guess, then step through `twice`. Which row had the crime in it already?
10. Which box holds the answer?

## Traps

- **Filling the rows from few members to many.** Ask who last changed the row they are reading. Step through the picture that goes up, then let them run `reuse-trap`.
- **Counting crimes instead of members.** Ask how many people two crimes of 2 members each need. Let them run `member-budget-trap`.
- **Stopping the member loop one short.** Ask whether a group of 3 can carry out a crime that needs all 3. Let them run `crime-fills-group`.
- **Counting only the exact target.** Ask whether earning 5 meets a target of 3. Let them run `exact-profit-trap`.
- **Skipping a crime that earns more than the column asks for.** Ask what the rest of the set still has to earn. Let them run `example-1`.

## Prerequisites

- Grids stored as lists of lists, and a loop that counts down.
- Taking a remainder to keep a large count small.
- The 0/1 knapsack with one limit helps, but isn't needed.
