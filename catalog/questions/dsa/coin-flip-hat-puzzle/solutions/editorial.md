## Try every flip

One flip has to turn the whole board into the right number. With 64 coins to pick from, it isn't clear which one does it.

There are only 65 moves, though: flip nothing, or flip one of the 64 cells. So try them all. For each move, read the whole board, list the cells showing heads, and XOR their numbers. Then compare the result with the secret. Flipping nothing is tried first, because it must return -1.

The picture below runs this on the first example. Watch the value under each coin.

<figure data-figure="every-flip"></figure>

Every move is checked, so the answer can't be missed. But every move reads all the coins again. For n cells that is O(n²) time: up to 65 × 64 = 4,160 coins read on this board. The list of cells showing heads takes O(n) space.

Yet only one coin changes between tries. We should be able to say what that coin does without reading the other 63.

## Decode, then flip the gap cell

XOR works on binary digits. A one in a number flips that digit of the result, and a zero leaves it alone. So XORing in the same number twice changes nothing.

Now flip cell `k`. If it was tails, `k` joins the XOR. If it was heads, `k` leaves the XOR, which is the same as XORing it in a second time: the two copies cancel. **Either way, the new value is `value ^ k`.**

The picture below shows the same flips in binary. The orange columns are the ones in the cell's number. Only those digits of the value change.

<figure data-figure="flip-digits"></figure>

So we don't need to search. We want `value ^ k` to equal `secret`. The number `k` must have a one in each digit where the two differ, and a zero everywhere else. That number is `value ^ secret`.

Read the board once to get `value`, then work out `gap = value ^ secret`. The picture below does this on the third example, where the coin to flip already shows heads.

<figure data-figure="read-once"></figure>

### Why it always works

A number from 0 to 63 fits in six binary digits, and so does the XOR of any of them. So `gap` is always from 0 to 63, and there is a cell with that number. No other number has the same digits, so no other cell works.

One case needs care. A `gap` of 0 means the board already decodes to the secret. Returning it as it stands would tell us to flip cell 0. That flip does no harm to the value, but the task asks for -1. The test `corner-already-right` catches this.

### Cost

Each of the n = 64 cells is read once, so this is O(n) time. We store the value and the gap, which is O(1) space.
