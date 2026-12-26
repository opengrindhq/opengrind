## Pick the tallest each round

The names have to move, but the heights decide where. The two sit in separate lists, joined only by position.

The simplest way never moves anything. Look at everyone, find the tallest person, and write down their name. Then look at everyone who is left, and do it again.

The picture below runs this on the third example, with one row for each round. Watch how many cells fill with colour.

<figure data-figure="rounds"></figure>

It is correct. When a name is written, everyone taller already has a place. The position of the tallest person finds both the height and the name, so shared names do no harm.

But it repeats its work. Four people take 4 + 3 + 2 + 1 = 10 looks. A thousand people take about 500,000. That is O(n²) time, and O(n) space for the people left and the answer.

## Pair each name with its height and sort

Sorting puts the heights in order without all those rounds. But sort `heights` alone, and nothing says which name each height belongs to.

### Why a lookup by name fails

One tempting fix keeps one height for each name, then sorts the names by that height. It works until two people share a name. The picture below runs it on `names = ["Sam", "Eve", "Sam", "Eve"]` and `heights = [150, 170, 180, 160]`. Watch what the second Sam does to the first.

<figure data-figure="name-clash"></figure>

A name doesn't say which person is meant. Their own height does, because no two heights are the same.

### Keep the two together

So tie each name to its height before anything moves, and sort the pairs. A pair moves as one unit, so a name can never end up beside someone else's height.

The picture below does this on the third example. Watch the two people called Dev: each keeps their own height through the sort.

<figure data-figure="whole-pairs"></figure>

After the sort, each pair is shorter than every pair before it. Reading the names from left to right is the answer. The heights have done their job and are left behind.

Mind the direction. Most sorts put the smallest first, so ask for the reverse. On `names = ["Amy", "Ben"]` and `heights = [50, 60]`, forgetting that returns `["Amy", "Ben"]`, but the answer is `["Ben", "Amy"]`.

Sorting the positions `0` to `n - 1` by their heights works too. A position leads to both the name and the height, just as a pair holds both.

### Cost

Making the pairs and reading the names each take one pass. The sort takes O(n log n) time, and that is the largest part. The pairs and the answer take O(n) space.
