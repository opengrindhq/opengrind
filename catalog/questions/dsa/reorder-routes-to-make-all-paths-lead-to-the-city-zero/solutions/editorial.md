## Ask which side the capital is on, for each road

An arrow alone doesn't say whether a road is right. A road from 2 to 0 and a road from 5 to 4 can both be fine, even though only one of them ends at the capital. What matters is whether the road leads toward city 0 or away from it.

Here is one way to tell. Take the road out. The roads form no loops, so the cities split into two sides, and that road was the only link between them. It has to start on the far side and end on the capital's side. If it starts on the capital's side, turn it around.

The picture below does this for every road of the fourth example. Each search ignores the arrows, because we only ask which cities are still joined to the capital.

<figure data-figure="cut-each"></figure>

This is correct, because each road is judged by its own cut. But each cut needs a new search, and a search can visit nearly every city. With 50,000 cities that can take over two billion steps. The time is O(n²). The list of neighbours and the search take O(n) space.

## Walk outward from the capital

Those searches keep visiting the same cities. Can one walk judge every road?

The first idea is to start at the capital and follow the arrows, counting every road we drive. The picture below shows what goes wrong.

<figure data-figure="arrows-only"></figure>

The road from 2 to 0 is already right, and that is why the walk can't take it. It never sees city 2, or the wrong road behind it.

So walk as if every road ran both ways, and read the arrow only when you cross. **A road crossed with its arrow leads away from the capital, so it must be turned. A road crossed against its arrow already leads back.**

To do this, store each road twice in the list of neighbours. The entry in the arrow's direction costs 1. The entry against it costs 0. Crossing a road to a new city adds its cost to the count.

The picture below runs this on the same example. Watch each arrow at the moment a new city turns blue. The steps that look back at a city we have seen add nothing.

<figure data-figure="walk"></figure>

This version takes the waiting cities in the order they were found, which is called breadth-first search. The order doesn't matter here. Depth-first search gives the same count, because each city is still entered by the same road.

### Why it's correct

There are no loops, so each city has only one route to the capital. The road the walk enters it by is the first road of that route. It must point back the way we came.

If every such road points back, each city can go from road to road until it reaches city 0. So the roads we count must all be turned, and turning them is enough.

### The near miss

It is tempting to count every road that doesn't end at city 0. On `n = 3` and `connections = [[1, 0], [2, 1]]`, that counts the road from 2 to 1 and returns 1. But city 2 already reaches the capital through city 1, so the answer is 0.

### Cost

Each city waits once, and each road is looked at twice, once from each end. That is O(n) time. The neighbours, the seen marks and the waiting cities take O(n) space.
