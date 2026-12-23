## Try every ladder count

Bricks and ladders are easy to spend and hard to spend well. When you meet a climb, you don't know if a bigger one is coming.

So keep every option open. You could try both ways to pay at every climb, but that doubles the work each time. Most of those ways are not worth keeping. If two ways reach the same building with the same number of ladders used, only the one with more bricks left matters.

Keep one number for each count of ladders used: the most bricks you can have left. At a climb, each number leads to two others. Paying with bricks keeps the ladder count and lowers the number. Using a ladder adds one to the count and keeps the number. A step that goes down or stays level copies the row unchanged.

The picture below fills one row for each building. Watch where the last cell of each row comes from.

<figure data-figure="every-count"></figure>

When a row has no way left, the answer is the building before it. This is correct, because no useful way is dropped.

With `n` buildings and `L` ladders, each step scans `L + 1` numbers. That is O(n · L) time and O(L) space. With 100,000 of each, it is up to 10 billion checks, which is too slow.

## Ladders on the biggest climbs so far

A quick rule would be to use the ladders first and the bricks after. The picture below tries it on the same buildings.

<figure data-figure="ladders-early"></figure>

It gets stuck because a ladder went to a climb of 3. A ladder covers any climb, so it saves the most bricks on the biggest ones. The best plan puts the ladders on the biggest climbs and pays for the rest with bricks.

We don't know the biggest climbs in advance, but we don't need to. A choice can change later. Suppose there is one climb too many for the ladders. Take the smallest of them, the new one included, and pay for it with bricks. The rest keep their ladders.

The climbs on ladders sit in a min-heap, a structure that hands back its smallest item fast. Taking the best choice at each step like this is called a greedy method. In the picture below, watch the climb of 3 turn from blue to orange.

<figure data-figure="smallest-gives-up"></figure>

### Why it never stops too early

At every building, the ladders cover the biggest climbs so far. So the bricks spent are the fewest that could have got you there. If even that is too many, no other way of paying gets there either.

A climb moved to bricks never needs its ladder back. The climbs on ladders were at least as big when it moved, and later swaps only make them bigger.

Two slips are easy to make. Always handing the ladder to the new climb goes wrong when the new climb is the smallest. And a step down must never enter the heap. On heights 5, 1, 3 with 1 brick and no ladders, it would count as a climb of −4 and add 4 bricks.

### Cost

Each climb enters the heap once and leaves at most once, and each move costs O(log n). So this is O(n log n) time. The heap never holds more than one climb above the number of ladders, and never more than `n`, so it is O(n) space.
