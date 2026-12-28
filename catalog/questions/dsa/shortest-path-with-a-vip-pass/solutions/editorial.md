## Shortest path over city and pass status

The pass is best used where leaving is dear, but it doubles the charge of the next city. You can't tell from one city alone whether to use it now or keep it.

The simplest method tries every trip that never repeats a city with the pass in the same state, and keeps the cheapest. It is correct, because such a repeat only adds cost. But the number of trips multiplies at every city, so with 20,000 cities it never finishes.

### Why one total per city is not enough

A shortest-path search avoids trying every trip. It keeps the smallest total found for each city and builds on that. The picture below does this on the fourth example. Watch what happens to the second total for city 1.

<figure data-figure="one-total"></figure>

City 1 kept 9, a trip that had used the pass. It threw away 11, a trip with the pass still unused. That trip had paid only 2 more, and it could leave city 1 for free. The kept trip had to pay double, 10.

### Keep the state of the pass too

So what must we know about a trip to price its next step? The city, and one of three states of the pass:

- **Unused.** Pay the charge, or use the pass now.
- **Just used,** on the step into this city. Leaving costs double.
- **Spent,** on an earlier step. Leaving costs the normal charge.

The picture below shows where each state leads.

<figure data-figure="step-rule"></figure>

**Two trips compete only when they are in the same city with the pass in the same state.** Then every step from there costs both of them the same, so the smaller total wins. Treat each pair of city and state as a place of its own, and this is a plain shortest-path question again.

Every step costs 0 or more. So the search can always take the smallest total not taken yet, try every road out of that city, and never take that city in that state again. This is Dijkstra's algorithm, run on pairs. The picture below runs it on the same example. This time city 1 keeps both 9 and 11.

<figure data-figure="settle"></figure>

The smallest total is found with a heap. When a pair gets a smaller total, its old entry stays in the heap. The code skips that entry when it comes out, because the pair now holds less.

### Why it's correct

When a total is taken, every other unfinished trip has already paid at least as much. More steps can't make it cheaper, so the total taken is final. That also holds for the destination, in any state: the first time it is taken, that total is the answer. If it is never taken, no trip exists and the answer is `-1`.

Stop when the destination is taken, not when it first gets a total. In the fourth example, city 3 first gets 25. The answer is 16.

The other near-miss forgets the doubling and goes straight from unused to spent. On `doubled-next-trap` that returns 3, but the answer is 6.

### Cost

Write `n` for the cities and `m` for the roads. There are `3n` pairs, and each road is tried a few times from each end. Every try may add a heap entry, which costs O(log n). That is O((n + m) log n) time. The roads, the totals and the heap take O(n + m) space.
