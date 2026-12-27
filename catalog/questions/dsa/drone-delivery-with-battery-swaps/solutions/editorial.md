## Search over cell, battery and vouchers

The customer can be further away than one battery lasts. So the best route may step aside to a kiosk and come back over cells it has already crossed.

Trying every route works, but each move has up to four choices, so the number of routes explodes.

With an endless battery, breadth-first search would do. Keep a queue, a line of cells waiting their turn. Take the front cell off, and let each new neighbour join the back with one more move. Cells come off in order of their moves, so each cell needs only its first arrival.

It is tempting to carry the battery along and still visit each cell once. The picture below tries that on the fourth example. Watch the cell above the kiosk.

<figure data-figure="one-visit"></figure>

The first arrival has 1 unit left and can't finish. The second, back from the kiosk, has 2 and could. The search threw it away and returned -1, but the answer is 6.

**What you can do next depends on the cell and on the battery left.** So visit each pair of the two once, not each cell once. A pair like this is called a state. The picture below gives every state a square of its own. Watch column 2: it comes off twice, in two different squares.

<figure data-figure="battery-squares"></figure>

### Adding the vouchers

The vouchers left also change what you can do next, so they belong in the state too. Picture one table of squares for each number of vouchers left.

Spending a voucher moves you to the full row of the next table, in the same column. The drone stays where it is, so this step adds no move. If it joined the back of the queue, it would stand behind squares that took more moves.

**So a voucher step joins the front, and an ordinary move joins the back.** The picture below runs this with a battery of 1 and one voucher. Watch the queue: its counts never go down from front to back.

<figure data-figure="free-voucher"></figure>

This search with free steps at the front is called 0-1 BFS.

### Why it's correct

Every step between squares is a legal move or a voucher spent, and every legal one is there. The queue stays in order of moves. So the first time the customer comes off, in any square, no other route has fewer moves. If the queue runs empty first, every reachable square was tried, and the answer is -1.

The front matters. Test `voucher-order-trap` has a straight way that takes 4 moves and three vouchers, and a way over kiosks that takes 6 moves. With voucher steps at the back, the longer way arrives first and the search returns 6.

### Cost

There are `rows × columns` cells, `battery + 1` battery levels and `vouchers + 1` voucher counts. Each square joins the queue at most once and looks at four neighbours and one voucher step. So time and space are both O(rows × columns × battery × vouchers). At the largest sizes that is 184,500 squares.
