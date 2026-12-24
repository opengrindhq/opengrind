## Recount for every slot

Each `k` tells us how many people stand in front, but only the ones at least as tall. We don't know who those people are until the line is built.

So the order in which we place people matters. Suppose the shortest go in first, each at the place its `k` asks for. The picture below tries this on the fourth example. Watch `[4, 0]`, who asked for nobody in front.

<figure data-figure="shortest-first"></figure>

Its place was right, and then taller people landed in front of it. A place is only settled once nobody still waiting can count for that person.

That suggests the opposite order. Take the tallest people first. Anyone placed later is shorter, or the same height, and a shorter person never counts for a taller one. For two people of equal height, take the one with the smaller `k` first, because that one stands in front.

Now find each person's place the careful way. Try the slots from the front. For each slot, count the people in front of it who are at least as tall, and stop when the count equals `k`. The picture below runs this on the same people.

<figure data-figure="recount"></figure>

It is correct, but each try counts again from scratch. For `n` people that is up to `n` tries each, with up to `n` people counted in each try: O(n³) time. With 2,000 people of the same height, it is more than a billion looks. The line takes O(n) space.

## Insert tallest first, at the count

Look at the counts in that last picture. In front of place 1 the count was 1, and in front of place 2 it was 2. It could not be anything else: everyone already in line is at least as tall as the person going in, so everyone in front counts.

So there is nothing to search for. Place `k`, counting from 0, has exactly `k` people in front. Insert the person there.

<figure data-figure="tallest-first"></figure>

In the code, this is one sort and one insert for each person. Taking the best next item in a fixed order, and never undoing a choice, makes it a greedy algorithm.

### Why nothing breaks later

An insert moves everyone behind it back one place. Their numbers stay right only if the newcomer doesn't count for them.

If they are taller, it doesn't. Could someone of the same height be behind the newcomer? No. Equal people go in by growing `k`, so the newcomer goes in behind them all.

That is why the tie rule matters. Take `[[0, 0], [0, 1], [2, 0]]`, and place the larger `k` first among the equals. `[2, 0]` goes in, then `[0, 1]` behind it. Then `[0, 0]` goes to the front, and `[0, 1]` has two people in front instead of one.

### Cost

The sort takes O(n log n) time. An insert into a list moves everyone behind it, up to `n` people, so all the inserts together take O(n²) time. For 2,000 people that is at most about 2 million moves, which is fast. The sorted order and the line take O(n) space.
