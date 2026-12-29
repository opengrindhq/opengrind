## Cheapest route with room, repeated

Finding the cheapest route for one unit is easy. The hard part is that units share hubs. A unit that takes the last place in a cheap hub can push a later unit onto a very dear route.

### First try: cheapest route first

Trying every way to split the units would work, but the number of splits is enormous. So try something quick. List all the routes, cheapest first. Go down the list once, and send as many units on each route as still fit.

The picture below does this on the first example. Watch who fills hub 0.

<figure data-figure="cheapest-first"></figure>

It pays 27, but 17 is possible. Supplier 0 took three places in hub 0, though hub 1 would have cost it only 1 more. Supplier 1 got one place, and its other units paid 9 each.

### Let a later unit move an earlier one

Hub 0 is full, and supplier 1 still has units. The picture below compares two ways to send one more.

<figure data-figure="swap"></figure>

In the swap, supplier 1's unit takes a place in hub 0. Supplier 0 takes one unit back from there, so its cost is subtracted. That unit goes through hub 1 instead. The whole change costs 4, not 9.

So a route may also go backwards over a link that carries units. Going backwards takes a unit off that link and gives its cost back. In the code, every link has an opposite link with the negative cost. It starts with no room, and gains room when units are sent.

### Turn every limit into a link

A search can check how much room a link has. A hub's limit isn't on a link, though. Units reach the hub from many suppliers and leave to many destinations, and the limit counts them all together.

So draw each hub as two boxes, with one link between them. That link's room is the hub's capacity. Supplies and demands become links in the same way, from an added source and into an added sink.

<figure data-figure="links"></figure>

Now every plan is a flow from source to sink, and we want the cheapest one that carries all the demand.

### The whole run

Find the cheapest route from source to sink that has room. Send as much as its tightest link allows, and repeat. The picture below shows one search at each step. It leaves out the source, the sink and the inside of the hubs, but the table shows what they have left. In the last step, watch supplier 0's units move.

<figure data-figure="rounds"></figure>

Sending along the cheapest route with room, again and again, is called successive shortest paths. It solves the minimum-cost flow problem.

If no route has room and some demand is unmet, the answer is `-1`. On the second example, the suppliers run out after 4 units, but 5 are needed.

Because opposite links have negative costs, a node that looks finished can still get cheaper. Dijkstra's algorithm settles each node once, so it can go wrong here. The code uses Bellman-Ford with a queue instead: whenever a node gets cheaper, it goes back in the queue so its links are checked again.

### Why it is correct

A plan is the cheapest for its number of units unless some of them can be moved to save money. Such a move is a loop of links with room whose costs add up to less than zero.

At the start nothing is sent and there is no such loop. Sending along the cheapest route never creates one: if it did, a cheaper route would have existed. So after every step we have the cheapest plan for the units sent so far, and at the end for the whole demand.

The near-miss is to leave out the opposite links. On the first example that version returns 27.

### Cost

Let V be the number of nodes and E the number of links. One search takes O(V × E) time at worst, though it is usually far quicker. With F the number of times we send, the total is O(F × V × E). Every send moves at least one unit, so F is at most the total demand. In practice each send moves many units.

The links and the queue take O(V + E) space.
