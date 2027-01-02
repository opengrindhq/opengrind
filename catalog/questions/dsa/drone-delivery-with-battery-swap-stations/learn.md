## Pattern

Breadth-first search where a state is more than a position: the cell, the charge left and the vouchers left.

## Key insight

Two drones on the same cell can do different things next if their charge or their vouchers differ. So visit each combination of cell, charge and vouchers once, not each cell once. At a kiosk, keep both choices: decline and swap.

## Questions that lead there

1. Show `question`. How long is the only way to the customer, and how far does one battery go?
2. The drone lands on the first kiosk. What does it gain by swapping there, and what does it lose?
3. How would you find the answer with no cleverness at all? Show `every-route`, then step through it.
4. Why does every route in that tree come to an end? Why is it still too slow?
5. With an endless battery, how would you find the fewest moves?
6. Now carry the charge along, visit each cell once, and swap at the first kiosk. Show `one-visit`, then step through it.
7. Which choice did that search never try?
8. Two drones are on the same cell. What must be equal before you can forget one of them?
9. Give each combination its own square. Where does a move lead, and where does a swap lead? Show `squares`, then step through it.
10. At kiosk B, one drone has more charge and the other has the voucher. Which one would you keep?
11. The customer leaves the queue for the first time. Why can't a shorter route turn up later?
12. How many combinations are there on a 40 by 40 grid with a battery of 30 and 3 vouchers?

## Traps

- **Visiting each cell once.** Ask what is different about two arrivals at the same cell. Let them run `two-kiosks`.
- **Always swapping at a kiosk.** Ask how much charge the swap adds when the battery is nearly full. Let them run `two-kiosks`.
- **Never using a voucher up.** Ask how many swaps the route needs and how many vouchers there are. Let them run `voucher-trap`.
- **Dropping a drone with no charge too early.** Ask whether it may already be at the customer. Let them run `min-size-stranded`.
- **Ignoring the kiosks.** Ask how far the drone gets on one battery. Let them run `example-2`.

## Prerequisites

- Breadth-first search with a queue, and why the first arrival takes the fewest moves.
- Checking that a neighbour is inside the grid and may be entered.
- Using several values together as one key, or turning them into one array index.
