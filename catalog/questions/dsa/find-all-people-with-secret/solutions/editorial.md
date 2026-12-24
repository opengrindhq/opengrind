## Sweep each moment until nothing changes

A meeting passes the secret on only if one of its people knows it by then. So whether a meeting matters depends on what happened before it.

That suggests an order: sort the meetings by time. Then nothing we decide later can change an earlier meeting.

Going through the sorted list once is almost right. The trouble is meetings that share a time. The secret can pass through several of them at that one moment, and the list may hold them in the wrong order.

The picture below makes one pass over the fourth example. Watch the meeting of 2 and 3. It is looked at just before person 2 hears the secret.

<figure data-figure="one-pass"></figure>

The pass misses persons 3 and 4. The test `same-moment-reversed` catches the same mistake.

One fix is to stay at a moment until it is settled. Sweep over its meetings again and again, until a whole sweep tells nobody anything new. Then move to the next moment.

<figure data-figure="sweeps"></figure>

This is correct. When a sweep changes nothing, no meeting of that moment has one person who knows and one who doesn't.

It is also slow. In the worst order, each sweep carries the secret only one link along a chain. A chain of 100,000 meetings at one moment then needs about 100,000 sweeps over 100,000 meetings, about 10 billion looks. With `m` meetings that is O(m² + n) time, and O(n + m) space.

## Spread through each moment

The sweeps keep looking at meetings that have nothing new to pass on. We'd rather follow the secret itself.

Within one moment, the order of meetings doesn't matter. So draw that moment alone: people are the nodes, and its meetings are the links. Everyone joined to a person who knows, by any chain of links, hears the secret at that moment.

The picture below handles each moment as one small graph. Watch the line between 5 and 6. Its moment ends before person 5 knows, so it is dropped.

<figure data-figure="moments"></figure>

To find everyone joined to someone who knows, search the graph. Put everyone in this moment who already knows on a stack. Take one person off and look at each person they meet now. Anyone who hears the secret for the first time goes on the stack too.

The next picture shows that search, from time 4 onwards.

<figure data-figure="search"></figure>

This is a depth-first search with several starting points. A queue in place of the stack makes it breadth-first, and reaches the same people.

### Why it is correct

The search follows every link from every person who knows, so nobody joined to them is missed. It uses only links of the current moment, so nobody hears the secret through a meeting that is over.

Two slips break it:

- **Keeping the links of earlier moments.** On `early-meeting`, persons 1 and 2 meet at time 3. Person 2 hears the secret at time 7, and an old link would wrongly pass it back to person 1.
- **Starting from only one person who knows.** In the fourth example, persons 0 and 1 both know at time 4, and no link of that moment joins them. Starting from person 0 alone misses 2, 3 and 4.

### Cost

Sorting `m` meetings takes O(m log m) time. After that, each meeting joins one graph and is looked at once from each side. Building the answer goes over all `n` people. The total is O(m log m + n) time and O(n + m) space.

Build each graph from only the people who meet at that moment. Clearing a list for all `n` people at every moment would cost O(n) each time, and there can be 100,000 moments.
