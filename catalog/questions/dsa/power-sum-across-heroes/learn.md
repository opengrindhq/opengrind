## Pattern

Sort, then carry one sum from item to item. Each new item is in or out of every earlier group, so the sum doubles.

## Key insight

In sorted order, a new hero can join any earlier group without changing its weakest. So one running total, the weakest strengths of every group so far, gives each hero's whole share: its square times (running total + its own strength).

## Questions that lead there

1. Show `question`. Which heroes of a group decide its power? Does the order of the list matter?
2. How many groups do 100,000 heroes make? Can we list them?
3. If order doesn't matter, what may we do to the list first?
4. Fix a strongest and a weakest hero. Who else can join without changing the power? Show `every-weakest`, then step through it.
5. How many pairs is that for 100,000 heroes?
6. Look down one column of the grid. What is the same in every group there? What is left to add up?
7. A new hero arrives, the strongest so far. Put it into an earlier group. What happens to the weakest?
8. So what happens to the sum of all the weakest strengths? Show `joining`, then step through it.
9. In which of those groups is the new hero the strongest?
10. So what does one hero add to the answer? Show `hero-walk`, then step through it.
11. What if two heroes have the same strength?

## Traps

- **Removing repeated strengths.** Ask: "Are two heroes of strength 2 one hero or two?" Let them run `two-equal-trap`.
- **Skipping the sort.** Ask: "If a weaker hero arrives later, does the weakest stay the same?" Let them run `falling-run`.
- **Forgetting the hero alone.** A group of one counts, with its strength cubed. Let them run `lone-hero`.
- **Growing the sum too early.** The hero's own share needs the sum from before it arrived. Let them run `example-1`.
- **Adding without doubling.** Each earlier group stays and also gets a copy with the new hero. Let them run `rising-run`.
- **Overflow.** In Java or C++, a square not yet reduced, times the sum, passes 64 bits. Let them run `two-at-the-limit`.

## Prerequisites

- Sorting an array.
- Counting choices: `k` heroes, each in or out, make `2^k` groups.
- Taking remainders as you add and multiply.
