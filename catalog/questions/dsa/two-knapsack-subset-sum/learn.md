## Pattern

0/1 knapsack with two capacities: dynamic programming over the weight in each knapsack, with each item used at most once.

## Key insight

Which items are packed doesn't matter later. Only the weight in each knapsack does. So keep one true or false for each pair of weights. An item of weight x turns a cell true when the cell x rows up or x columns left was true before it. Walk both weights from the largest down, so that no item is packed twice.

## Questions that lead there

1. Show `question`. What are the choices for one item?
2. Would you fill the larger knapsack as full as you can, then use what is left? Try it on the items 4, 6, 3 and 9, with room for 5 and 7.
3. How would you find the best total with no cleverness at all? Show `packings`, then step through it. Before each step, ask which new packings will join the list.
4. How long can the list get with 100 items?
5. At the last step, compare the two orange boxes. Would any later item fit one and not the other? So what is worth remembering about a packing, and what isn't?
6. How many different pairs of weights can there be? What shape gives every pair its own place?
7. Show `reach` at its start. What does one cell mean? If the 2 goes in the first knapsack, which cell turns true? And in the second?
8. Step through `reach`. Why can cell 0, 2 not lead to the right when the 3 is added? What happens when the 5 reaches a cell that is already true?
9. Where is the answer in the finished grid?
10. We change one grid in place. In which order should we visit the cells? Let them guess, then step through `up`. At cells 1, 1 and 2, 0, who turned the orange cells true?
11. Step through `down`. Why is every cell it reads safe?

## Traps

- **Adding the two capacities into one.** Ask which knapsack an item of weight 6 goes into when both hold 5. Let them run `pool-trap`.
- **Filling the larger knapsack first.** Ask what is left for the other one once 4 and 3 are used. Let them run `example-1`.
- **Walking the weights from small to large.** Ask who turned true the cell they just read. Step through the picture that goes up, then let them run `reuse-trap`.
- **Turning only one loop around.** The item can still go in both knapsacks at once. Let them run `reuse-trap` again.
- **Stopping both loops at the item's weight.** That works with one knapsack. Here an item can go in the second while the first is lighter than the item. Let them run `single-fits-second`.
- **Reading the answer only from the last cell.** The best packing may leave room in both knapsacks. Let them run `example-1`.

## Prerequisites

- Grids stored as lists of lists, and nested loops that count down.
- The 0/1 knapsack with one capacity helps, but isn't needed.
