## Pattern

Greedy with sorted counts: work from the smallest value up, because the smallest card left never has a choice.

## Key insight

The smallest number left can only be the first card of a group. So every card of it that is left must start a group, and the rest of each group is fixed. Nothing is ever taken back.

## Questions that lead there

1. Show `question`. How many groups will there be, and what must be true of the length of the hand?
2. Pick a card from the middle of the hand. Which places in a group could it take?
3. Now take the smallest number in the hand. Which place can it take, and why no other?
4. If two cards show that smallest number, how many groups start there? Which other cards do they need?
5. Show `sweep` and step once. The green block is two rows tall and three numbers wide. What does each row stand for?
6. Before the next step: is any card of 2 left? What should the code do there?
7. Step to 3. Three cards showed 3 at the start. Why does only one group start now?
8. Show `runs-short`. How many groups start at 3, and how many cards of 4 do they need? Could a different split save this hand?
9. Would a set of the numbers do instead of counts? Show `lost-copy`, then step through it.
10. Each card is taken once. So what is the slowest part of the code?

## Traps

- **Dropping duplicates.** Ask: "If a number appears twice, how many groups can it help?" Let them run `trap-set`.
- **Checking that a number is there, not how many.** Ask: "Three groups start at 3. Are two cards of 4 enough?" Let them run `short-later`.
- **Checking only the ends of a run.** Ask: "Does a run from 1 to 3 always hold 1, 2 and 3?" Let them run `trap-endpoints`.

## Prerequisites

- Counting how often each value occurs, with a hash map.
- Sorting a list of numbers.
