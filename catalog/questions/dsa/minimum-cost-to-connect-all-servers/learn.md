## Pattern

A cheapest way to link everything, where the items lie on a line. Ask what any plan must pay, then find a plan that pays exactly that.

## Key insight

Every gap between neighbours in value order must be crossed by some link. Linking just the neighbours crosses each gap once, so the cost is the largest value minus the smallest.

## Questions that lead there

1. Show `question`. What does it cost to link 4 and 9? Where do you see that cost on the line?
2. What if you link each server to the next one in the list? Show `given-order`, then step through it.
3. Which stretches did that plan pay for twice?
4. Show `one-stretch` up to the gap. What happens if no link crosses this gap?
5. Now show every link that crosses. What is the least any of them can cost? Which one costs exactly that?
6. That is true of every gap. So which links would you choose? Show `pay-once`, then step through it.
7. Look at the last step. The bars lie end to end. How long are they all together?
8. Which servers do you need to know to get that length? Do you still need to sort?
9. Show `two-ends`, then step through it. Why does 6 change nothing?
10. What do two servers with the same value cost to link?

## Traps

- **Linking in the order of the list.** Ask: "Is the next server in the list the nearest one?" Let them run `trap-chain`.
- **Linking every server to the first one.** Ask: "Do two of those links run over the same stretch?" Let them run `example-1`.
- **Starting the smallest value at zero.** Ask: "What if every server is above zero?" Let them run `two-servers`.

## Prerequisites

- Absolute difference as a distance on a number line.
- Finding the smallest and largest values in one pass.
- Sorting a list.
