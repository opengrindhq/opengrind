## Rescan until nothing changes

A key is no use while it lies in a locked room. So counting keys doesn't help. We have to find out which rooms we can really get into.

The simplest way is to keep a set of entered rooms, starting with room 0. Sweep over all the rooms in order. In each entered room, use every key and add the rooms they open to the set. If a sweep opens anything, sweep again.

The picture below runs this on the fourth example. Watch room 4: it opens during the first sweep, but only after the sweep has passed it.

<figure data-figure="sweeps"></figure>

It is correct. Every room added was opened by a key from an entered room. When a sweep adds nothing, no key we can reach opens a new room.

It is also wasteful, because each sweep reads the same keys again. In `large-backward-chain`, no sweep opens more than two rooms, so 1,000 rooms take 999 sweeps. With `K` keys in total, that is O(n × (n + K)) time. The set takes O(n) space.

## Search outward from room 0

A room's keys never change. Once we have read them, there is nothing more to learn from that room. So each room needs reading only once, as soon as it is open or at any time later.

What we need is a list of rooms that are open but not yet read. Take one from it, read its keys, and add each room they open for the first time. When the list is empty, we are done.

Here the list is a stack: we take the room we added last. The picture below runs it on the same example. Watch the keys to rooms 2 and 0, which turn up again and are skipped.

<figure data-figure="search"></figure>

If each key is an arrow from its room to the room it opens, the question asks which rooms the arrows lead to from room 0. Following arrows this way, with a stack, is called depth-first search. With a queue it would be breadth-first search. The rooms are entered in another order, but the answer is the same.

### Why nothing is missed

Suppose a room can be reached, but we never entered it. Follow the route to it from room 0. Somewhere, an entered room holds the key to a room we didn't enter. But we read every key in every entered room, so we would have opened it.

Rooms 3 and 6 show the other side. Each holds the key to the other, so every key you would need does exist. Neither can be opened first. Checking only that every room has a key somewhere returns `true` on `two-cycles-trap`, where the answer is `false`.

Mark a room when it goes on the stack, not when it comes off. Otherwise two rooms with the same key can put it on twice. With no marks at all, a loop of keys, as in `cycle-all-reachable`, never ends.

### Cost

Each room goes on the stack at most once, and each key is read at most once. That is O(n + K) time. The marks and the stack hold at most `n` rooms, so it is O(n) space.
