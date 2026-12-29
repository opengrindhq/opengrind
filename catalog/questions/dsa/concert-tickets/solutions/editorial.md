## Scan for each customer

Finding the best ticket for one customer is easy. The hard part is that every sale changes what the next customer can buy.

The simplest way is to keep a list of unsold tickets. For each customer, look at all of them and remember the most expensive one within budget. Take it off the list, or answer -1 if nothing fits.

The picture below runs this on the fourth example. Watch the tickets on arrival: every customer searches the whole list again.

<figure data-figure="scan"></figure>

With `n` tickets and `m` customers, that is O(n × m) time and O(n) space for the list. At 100,000 of each it means at least 5 billion looks, because the list only shrinks by one per sale. We are asking nearly the same question again and again.

## Sorted prices with skip links

First, sort the prices. Now the tickets within budget are the first few, and a binary search finds the last of them. If it is unsold, it is the answer.

If it is sold, we need the nearest unsold ticket before it. Walking back one ticket at a time works, but it is slow after many sales. When all tickets cost the same, the last customer walks past almost every one.

Here is what helps: **a sold ticket never comes back.** Once a search has passed it, no later search needs to stop there. So a sold ticket can hold a link to an earlier place, and searches can jump.

Number the sorted tickets as slots 1 to `n`. Slot 0 stands for "no ticket". An unsold slot points to itself. When a slot sells, point it to the slot before it.

The picture below runs the same customers. Each search starts at the last slot within budget. Watch the second customer with budget 9: slot 3 is sold, and its link leads to slot 2.

<figure data-figure="skip-links"></figure>

Following links until a slot points to itself is the "find" of a structure called union-find, or disjoint-set. Each group is a run of sold slots, led by the unsold slot (or slot 0) just before them.

### Shorten the links as you go

Links that go back one slot at a time can still form a long chain. If tickets sell from the cheapest up, every slot points to its neighbour.

So each jump also repairs the link it uses. It points the slot to where its neighbour points, and lands there. This is called path halving. The picture below shows one search over six sold tickets.

<figure data-figure="shorter-walk"></figure>

That search takes three jumps, not six. The links stay shortened for whoever comes next.

### Why the answer is right

Every slot after the starting one is over budget. Every slot a link jumps over is sold. So the slot where the search stops is the most expensive unsold ticket within budget. If it stops at slot 0, there is none.

The slot one link down may be sold as well, so one jump is not enough. With prices 1 to 6 sold in order and one more budget of 6, following a single link sells the 5 twice. The right answer is -1.

The binary search must count a price equal to the budget as within it. With prices `[1, 2, 2]` and a first budget of 2, a search that stops before the 2s would sell the 1.

### Cost

Sorting takes O(n log n). Each customer costs one binary search, O(log n), plus the jumps. With path halving, the jumps are O(log n) per customer on average, even in the worst case. The total is O(n log n + m log n) time. The sorted prices and the links take O(n) space.

A sorted set that allows repeats, such as C++'s `multiset`, gives the same time. Find the last price within budget, then remove it. The links need only two arrays, so they also work in languages without such a set.
