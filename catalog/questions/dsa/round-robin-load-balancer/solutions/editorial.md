## Rotating position

Taking turns is easy while the list of servers stays the same. The hard part is a removal: the list changes under you, and the turn must still land on the right server.

Start without removals. Keep the servers in a list, and keep one number, `pos`, the place of the server due next. `next()` returns the server at `pos` and moves `pos` on by one. After the last place comes place 0. The remainder does both in one step: `pos = (pos + 1) % n`, where `n` is the number of servers. `add` puts the new server at the end, and `pos` has no reason to move.

### What a removal breaks

Taking a server out of a list closes the gap. Every server behind it moves one place left. The simplest `remove` stops there and leaves `pos` alone.

The picture below runs that version. The server that should go next is orange. Watch where it goes when `a` is removed.

<figure data-figure="skipped-server"></figure>

`c` was due and slid from place 2 to place 1. `pos` still said 2, so `d` was sent out and `c` lost its turn.

### Follow the server, not the number

`pos` is only a way to remember a server. So after a removal, ask one question: where is the server that is due now? The place of the removed server, `i`, gives the answer.

- **`i` is before `pos`.** The server that is due moved one place left, so take one from `pos`.
- **`i` is after `pos`.** The server that is due did not move. Leave `pos`.
- **`i` is `pos`.** The server that was due is gone, and the turn belongs to the one behind it. That one has just slid into the same place, so leave `pos` again.

One case is left. If the server that was due was also the last in the list, nothing slides in, and `pos` is one past the end. `pos % n`, with the new `n`, brings it back to 0.

The picture below runs the third example, which meets every case. At each removal, say where `pos` should be before you look.

<figure data-figure="turns"></figure>

### Why it's correct

One fact holds after every call: `pos` is the place of the server due next. The constructor makes it true, with place 0. `next` moves it to the following server, `add` disturbs nobody, and `remove` follows the server through all three cases. So each `next()` returns the right server.

Two near misses are worth knowing. Writing `i <= pos` in place of `i < pos` moves `pos` back when the server that was due leaves. On the test `remove-due`, the second `next()` then returns `a` again, when the answer is `c`.

The other keeps no position. It takes the front server off a queue and puts it at the back. That works until a server joins in the middle of a round. In the third example, `e` joins behind `b`, which has already had its turn, so the fourth `next()` returns `b` when the answer is `e`.

### Cost

`next` reads one place and does one sum, so it takes O(1) time. `add` writes at the end of the list, which is O(1) on average. `remove` looks for the server and closes the gap, which is O(n) for `n` servers. With at most 1000 servers, that is about a thousand small steps. The list takes O(n) space.
