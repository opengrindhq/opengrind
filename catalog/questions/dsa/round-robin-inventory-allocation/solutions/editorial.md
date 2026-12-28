## Hand out one unit at a time

Sorting the line is easy. The hard part is the rounds: a high bid gets you served first, but it doesn't get you served in full.

So start by doing exactly what the question says. Sort by bid, highest first, then by time. Go down the line, give one unit to everyone who still wants more, and start again.

The picture below runs this on the last example. Watch the last round, which stops partway.

<figure data-figure="unit-by-unit"></figure>

At the end, list whoever holds nothing. This is correct, because it follows the rules word for word.

### The trap

It is tempting to drop the rounds and serve each customer in full. The picture below does that to the same customers.

<figure data-figure="all-at-once"></figure>

Customer 68 is wrongly listed. In rounds, nobody gets a second unit before everyone has had a first turn. The test `bid-order-trap` catches this too.

### Cost

Sorting takes O(n log n) time. Each round reads all n customers, and there can be as many rounds as the largest quantity. With a stock of a billion, that is far too slow. Space is O(n).

## Full rounds, then one extra each

We don't have to deal the units to know who holds what. After `k` full rounds, a customer holds `k` units, or their whole quantity if that is smaller. That is `min(quantities[i], k)`.

Add those up and you have the units that `k` rounds need. More rounds never need fewer units. So if 3 rounds cost too much, 4 and 5 do as well.

That means one sum in the middle settles every count on one side of it. The picture below looks for the most full rounds that 6 units can pay for.

<figure data-figure="count-the-rounds"></figure>

Halving a range of possible answers like this is called binary search on the answer.

The full rounds may leave some units over, too few for one more round. They go down the line, one each, to customers who still want more.

<figure data-figure="units-left-over"></figure>

Skipping customers who want no more matters. In `example-3` the only customer wants 0. Hand them a leftover unit and they vanish from the list.

### Cost

Each sum reads n customers. A range of a billion counts needs about 30 sums. That is O(n log n + n log Q) time, where Q is the largest quantity, and O(n) space. A sum can reach 100 trillion, so use 64 bits in C++ and Java.

## Only the first round matters

The search works out how many units everyone holds. The question asks for less: who holds nothing?

Nobody ever gives a unit back. So a customer who gets one in the first round is off the list for good. The picture below walks the line once and crosses out every unit that can't change the list.

<figure data-figure="settled-early"></figure>

The other case is a stock that runs out during the first round. The picture below shows it on the first example.

<figure data-figure="stock-runs-out"></figure>

So walk the line once. Give one unit to each customer who wants any, while units last. Everyone else goes on the list.

### Why nothing is missed

A customer gets no unit in the first round for one of two reasons. They want 0, so no round serves them. Or the stock is already empty, so there is no later round. Either way they end with nothing.

The line is in bid order, not id order, so sort the list before returning it. The test `decreasing-times` catches a missing sort.

### Cost

One sort and one walk: O(n log n) time and O(n) space. The size of the stock no longer matters.

Keep the search for the harder question: how many units did each customer get?
