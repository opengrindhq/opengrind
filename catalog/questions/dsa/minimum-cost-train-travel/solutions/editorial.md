## Try every route

A cheap ticket now can leave you at a station where every ticket out is expensive. So you can't judge a ticket by its own fare.

The safe way is to try every route. Stand at station 0 and buy each ticket in turn. From wherever it lands, do the same again, until you reach the last station. Each visit then hands back the cheapest cost from there to the end.

The picture below runs this on the first example. Watch station 2: it comes up twice.

<figure data-figure="routes"></figure>

No route is skipped, so the answer is right. But each station between the first and the last can be used or left out. So every extra station doubles the number of routes. That is O(2^N) time, far too slow for 400 stations. The recursion is at most N calls deep, so it takes O(N) space.

## Cheapest cost per station

The way on from station 2 costs the same however we got there. So of all the routes that reach a station, only the cheapest matters. Keep one number for each station: `best[j]`, the cheapest cost to reach station `j`.

Now ask which ticket comes last on the way to station `j`. It starts at some earlier station `i`, and it costs `best[i] + price[i][j]` in all. Try every `i` before `j` and keep the smallest sum. We begin at station 0, so `best[0]` is 0.

In the picture below, each box is one entry of `best`. The arrows show every last ticket into the box being filled.

<figure data-figure="boxes"></figure>

### Why it is correct

Tickets only go forward. So when we fill the boxes from left to right, every box it needs is already final. The last ticket must start at one of those stations, and we try them all.

Could a dearer way to station `i` help later? No. Swap it for the cheapest way to `i`, keep the tickets after it, and the total only drops. Building each answer from smaller answers that are already final is called dynamic programming.

Only entries with `i < j` are ever read, so the filler never matters. With one station there is no box left to fill, and the answer is `best[0]`, which is 0.

### Two shortcuts that fail

**Always riding to the next station.** This adds up the short tickets and never looks at a long one. On `direct-beats-steps` it pays 20, but the answer is 5.

<figure data-figure="long-ticket"></figure>

**Always buying the cheapest next ticket.** On `greedy-trap` it pays 51, but the answer is 3. The boxes still count the ticket from station 0 to station 2, because they compare every last ticket.

<figure data-figure="cheapest-first"></figure>

### Cost

Station `j` compares `j` tickets, one from each earlier station. For 400 stations that is 79,800 sums in all, about half of N × N. So it takes O(N²) time. The boxes take O(N) space.
