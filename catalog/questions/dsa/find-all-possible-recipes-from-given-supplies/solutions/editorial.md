## Sweep until nothing changes

A dish can wait for another dish, and that one may come later in the list. So reading the list once, from top to bottom, can miss dishes.

The simplest fix is to keep reading it. Hold the set of items in hand, starting with the pantry. In each sweep, make every dish whose items are all in hand, and add it to the set. Then sweep the dishes that are left. Stop when a whole sweep makes nothing.

The picture below does this on the fourth example, one sweep at each step. Watch the last column: those dishes were checked and got nowhere.

<figure data-figure="sweeps"></figure>

This is correct. A dish is made only when all its items are in hand. And when a sweep makes nothing, nothing in hand has changed, so the next sweep would make nothing too.

The slow case is a chain listed backwards, where each sweep makes one dish. With `n` dishes of up to `k` items and `s` pantry items, that is O(n² × k + s) time. The space is O(n + s). For 100 dishes this is about half a million checks at most, which is fast enough. But most of those checks repeat.

## Count missing items and queue the finished ones

A sweep asks every dish whether it is ready. But a dish can only become ready when one of its own items arrives. So let each item that arrives tell the dishes that need it, and no others.

Draw an arrow from each item to every dish that needs it. For each dish, count the items it still waits for. When an item arrives, those counts go down by one. The dish is made when its count reaches zero.

Items that have arrived wait their turn in a queue, a line where the first in is the first out. It starts with the pantry. A made dish joins the back, because it may be an item for another dish.

The picture below runs this on the same example. Watch the sandwich: ham lowers its count early, but it is made only when bread is taken.

<figure data-figure="arrive"></figure>

Taking things in an order where everything they need comes first is called a topological sort. Building it from counts like these is Kahn's algorithm.

### Why it works

A count reaches zero only when every item of that dish has arrived. So each dish in the answer can be made.

Now take a dish that is left out. It still waits for an item that never arrived. That item is missing from the pantry, or it is another dish that is left out. So nothing could ever start it. In the picture, the dough and the starter wait for each other, and both counts stay at 1.

### The traps

Reading the list only once skips a dish for good when its item is made later. On `chain-listed-backwards` that finds the bread and misses the sandwich.

Another slip is to make a dish whenever its count drops, not only at zero. On `lone-dish-blocked`, water arrives and the onion doesn't, but the soup is made anyway.

### Cost

Say the dishes list `T` items in total. Each item joins the queue at most once, and each arrow is followed at most once. That is O(T + s) time. The counts, the arrows and the queue take O(T + s) space.
