## Try every route

The shortest way may be longer than one battery lasts. And at a kiosk, we can't tell yet whether the voucher is better spent here or later.

The simplest way is to try everything. From each cell, try every move. On a kiosk, try both choices: land and keep the voucher, or land and swap. A route stops when it reaches the customer or runs out of charge. Keep the fewest moves that reached the customer.

The picture below does this on a field of two rows by two, with one unit of charge and one voucher. Each way down the tree is one route.

<figure data-figure="every-route"></figure>

No route goes on forever, because every move uses charge and every swap uses a voucher. So this is correct. But each move can offer up to eight ways on: four directions, with two choices at a kiosk. With battery `B` and `K` vouchers, a route can have `B × (K + 1)` moves. The time can grow like O(8^(B × (K + 1))), with O(B × (K + 1)) space for the current route.

## Search over cell, charge and vouchers

Most of those routes fly over the same cells again and again. With an endless battery, one visit to each cell would be enough. Put the start in a queue, a line where cells join at the back and leave from the front. Each cell that leaves adds its new neighbours, one move further on. Cells then leave in order of moves, so the first arrival is the shortest. This is called breadth-first search.

It is tempting to do the same here: visit each cell once, and swap at the first kiosk. The picture below tries that on the first example. Watch what the swap at B gains.

<figure data-figure="one-visit"></figure>

The drone swapped while it still had 1 of its 2 units, so it gained just 1. At C it had no voucher, and a swap there was the one it needed.

**What the drone can do next depends on three things: its cell, its charge and its vouchers.** So visit each combination of the three once, not each cell once. Such a combination is called a state.

The picture below gives every state a square of its own. A move goes one row down. A swap leads to the top row of the other grid, where the voucher is spent. Watch column C, which is reached in three different squares.

<figure data-figure="squares"></figure>

At B, one drone has more charge and the other still has the voucher. The one with less charge turns out to be the one that finishes. The search didn't have to guess, because it kept both.

### Why it's correct

Two drones in the same state can do exactly the same things next. So only the first one to get there matters, and it took the fewest moves.

States leave the queue in order of moves. So the first time any state at the customer's cell leaves, no other route has fewer. If the queue runs empty first, every state the drone can reach was tried, and the answer is -1.

The order of two checks matters. Ask whether this is the customer before asking whether the battery is empty. On test `min-size-stranded` the drone lands on the customer with no charge. Checking the battery first drops it and returns -1, but the answer is 2.

### Cost

There are `R × C` cells, `B + 1` charge levels and `K + 1` voucher counts. Each state joins the queue at most once and looks at four neighbours. So time and space are both O(R × C × B × (K + 1)). At the largest sizes that is 198,400 states.
