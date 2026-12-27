## A queue for order, a set for duplicates, sorted lists for counting

One router has to answer three different questions. Which packet is oldest? Is this exact packet already stored? How many packets for one destination fall in a time range? No single list answers all three quickly.

A plain list of packets in arrival order does work. The oldest is at the front. But a duplicate check reads the whole list, and so does a count. With 50,000 packets stored and 50,000 counts, that is 2.5 billion reads.

So we store each packet in three places, one for each question.

- **A queue** holds the packets oldest first. A new packet joins the back, and packets leave from the front.
- **A set** holds the same packets. It says at once whether one is stored.
- **A list of times for each destination** is for counting. The timestamps never go down, so adding each one at the end keeps the list sorted.

The hard part is a packet leaving, because it must leave all three. The queue and the set are easy. For the list of times, one fact helps: packets leave in the order they came. So the packet leaving has the earliest time still counted in its destination's list. We never search for it, and we never delete from the middle. We only remember how many times at the front are gone.

The picture below runs the fourth example, one call per step. Watch the lists of times when a packet is dropped or forwarded: the next cross always goes right after the last one.

<figure data-figure="three-places"></figure>

### Count without reading the range

The packets to count sit side by side in a sorted list. So we need only two positions: the first time in the range, and the first time past it. Their difference is the count.

Each position comes from a binary search. It looks at the middle time, drops the half that can't hold the answer, and repeats. The search starts after the times that are gone, so a packet that left is never counted.

The picture below shows the four counts of the same example. The first two ask for the same range, before and after a drop.

<figure data-figure="two-cuts"></figure>

### Why it is correct

After every call, the queue, the set and the times not crossed out describe the same packets. An add puts a packet in all three. A drop and a forward share one helper, `_remove_oldest`, which takes it out of all three.

The usual mistake is to forget the set. The picture below shows it on the test `re-add-after-eviction`. The first packet is dropped, then comes again. It should be stored, but the set still calls it a duplicate.

<figure data-figure="never-cleared"></figure>

The order inside an add matters too. Check for a duplicate first, and only then make room. In the fourth example, the second 4, 7, 12 comes when the router is full. Making room first would drop a packet for nothing, and the next count would be 2 instead of 3.

### Cost

Let `n` be the number of packets ever added. A count does two binary searches, so it takes O(log n) time. For 100,000 times that is at most 17 looks each.

Adding and forwarding touch the ends of the queue and the list, and look up the set. With a hash set that is O(1) on average. C++ `set` and `map` are trees, so there it is O(log n).

The space is O(n). The set, and the packets waiting in the queue, never pass the memory limit, but the lists keep the times of packets that have left.
