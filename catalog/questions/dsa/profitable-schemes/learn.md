## Pattern

Add items one at a time to a table of counts, where each item is used at most once.

## Key insight

Each crime either joins a set or stays out. Two totals decide whether a set is a scheme: the members it uses and the profit it earns. Profit above the target is the same as reaching the target, so the profit total only needs to go up to the target. A table over (members used, profit reached) counts every set so far, and adding a crime adds the sets that take it.

## Questions that lead there

1. How many sets of crimes are there for 100 crimes?
2. What two totals decide whether a set is a scheme?
3. Once a set reaches the target profit, does extra profit change anything?
4. If you add a crime to the table, which old sets does it build on?
5. Why must the table be filled in one order and not the other?
6. Where is the answer after every crime has been added?

## Traps

- **Reusing a crime.** Ask: "If the table fills in the wrong order, how many times can one crime be added?" Let them run `reuse-trap`.
- **Counting crimes instead of members.** Ask: "Does a crime that needs three members use three members?" Let them run `member-budget-trap`.
- **Stopping the member loop one short.** Ask: "Can a crime that needs all 3 members be carried out by a group of 3?" Let them run `crime-fills-group`.
- **Exact profit only.** Ask: "Is a set that earns more than the target still a scheme?" Let them run `exact-profit-trap`.

## Prerequisites

- The 0/1 knapsack idea: each item is used at most once.
- Counting with tables, and reducing big counts modulo a prime.
