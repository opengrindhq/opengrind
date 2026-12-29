## Pattern

Binary search on the answer. Pick an ability, then search from the start to check whether the climber can reach the end with it.

## Key insight

A larger ability can still make every smaller jump. So the abilities are a run of failing ones followed by a run of working ones, and one check in the middle settles every ability on one side of it.

## Questions that lead there

1. Show `question`. What are the two kinds of move? Which cells may a jump pass over, and where may it land?
2. The end is five rows straight up. Does the climber need an ability of 5?
3. Suppose the ability is fixed. How would you find every cell the climber can get to?
4. Show `each-ability`. Step through ability 0. How do you know, when it stops, that it fails?
5. Step on to ability 2. What do the blue cells mean, and why does none of them help?
6. At which ability does a blue cell turn out to be free? Step on to the end.
7. What is the largest ability worth trying on this grid? What if that one fails?
8. How many checks could that take on a grid of 60 rows?
9. If ability 4 works, what do you know about 5? If ability 2 fails, what about 0 and 1?
10. Which ability would you check first? Show `halve`. Before each step, ask which abilities the check will settle.
11. When do you stop, and why is the ability where low and high meet the answer?

## Traps

- **A jump one short.** Ask: "With ability 3, how far can the climber jump?" Let them run `single-column-leap`, which returns -1 and not 3.
- **Letting a blocked cell stop a jump.** Ask which cell of a jump has to be free. Let them run `example-1`, which returns -1 and not 3.
- **Skipping the check of the largest ability.** Ask what low and high do when nothing works. Let them run `example-2`, which returns 2 and not -1.
- **Counting a step up as a jump.** Ask what the climber can do with ability 0. Let them run `example-3`, which returns 1 and not 0.
- **Forgetting the step down.** Ask whether the climber may have to go down first. Let them run `wall-gap`, which returns -1 and not 0.
- **Jumping down.** Ask which way jumps go. Let them run `island`, which returns 2 and not -1.

## Prerequisites

- Grids and neighbouring cells.
- A breadth-first search that visits each cell once.
- Binary search over a range of integers.
