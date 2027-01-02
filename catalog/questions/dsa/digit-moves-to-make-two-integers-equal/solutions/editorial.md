## Correct a total whenever a cheaper route turns up

Each move is simple. The hard part is the cost: you pay for every value you land on, so the shortest route may not be the cheapest.

Think of every value as a point, with a line to each value one move away. Leave out the primes. Now we need the cheapest route between two points. A sieve finds the primes first: it starts with every value marked prime, then strikes out the multiples of each prime.

Listing every route would work, but there are far too many. Instead, keep one number for each value: the least total found so far to reach it.

Start from `n` and take values from a queue, in the order they joined. Each one offers its neighbours a total: its own total plus the neighbour's value. If that is lower than what the neighbour has, we correct the neighbour and put it in the queue. The target is never queued.

The picture below turns 24 into 15. Watch the total of 15 change.

<figure data-figure="revisit"></figure>

The first route to reach 15 cost 64, and a later one cost 53. A search that kept the first total would return 64.

It can go wrong by more than that. In the picture below, the route with two extra moves is the cheaper one.

<figure data-figure="two-routes"></figure>

Correcting totals gives the right answer, because the queue empties only when no total can get lower. One shortcut helps: skip any total that is no lower than the target's.

The weakness is repeated work. When a value is corrected, its neighbours must be looked at again, and then theirs. From 5475 to 9000, this takes about 44,000 values from the queue, though fewer than 9,000 are not prime. At worst the time is O(V²), where V is the number of values, at most 10,000. The space is O(V).

## Cheapest route over the values

The repeats come from taking a value too early, before its total is final. So which total is safe to call final?

**The smallest one waiting.** Any other route to that value must pass through something else that is waiting, and that already costs at least as much. No value is negative, so the rest of the route can't bring the total down.

So always take the waiting value with the smallest total. The picture below repeats the example this way. Watch 15: it gets 53 early, but we return it only when it is taken.

<figure data-figure="cheapest-first"></figure>

This is Dijkstra's algorithm. The waiting values sit in a min-heap, a structure that always hands back its smallest item.

### Why it's correct

Every value is taken with its least total, so the target is too. When it is taken, everything still waiting costs at least as much, and we can stop. If the heap empties first, the target can't be reached, and the answer is -1.

### Near misses

- **Letting a 9 carry over.** Adding 1 to 39 gives 40, but that changes two digits. On `carry-trap` this mistake returns 79, and the answer is 439. Check the digit before you change it.
- **Testing only the two ends for primes.** On `prime-on-the-way` the route 10, 11, 21 looks best at 42. But 11 is prime, and the answer is 51.
- **Leaving out the start.** The total begins at `n`, not at 0. On `same-value-nine` that mistake returns 0 in place of 9.

### Cost

There are at most V = 10,000 values, each with at most eight neighbours. Each heap step costs O(log V), so the time is O(V log V). The sieve is cheaper than that. From 5475 to 9000, the heap hands back about 7,700 values, against 44,000 before. The totals, the sieve and the heap take O(V) space.
