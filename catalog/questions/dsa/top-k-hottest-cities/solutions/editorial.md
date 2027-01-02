## Rank the positions, then read the names

The temperatures decide which cities to return and in what order. But the answer is made of names, and those sit in another list.

The simplest way uses rounds. Look at every city, take the hottest, and write its name. Then look at all the others for the next hottest, and stop after `k` rounds.

That is correct, and fine when `k` is small. With 100,000 cities and `k = 3`, it takes about 300,000 looks. But `k` can be as large as the number of cities, and then it takes about 5 billion. Each round looks again at temperatures it has already seen. The cost is O(n × k).

One sort replaces all the rounds. It compares each temperature with only a few others, and then every city has its place.

### What should the sort move?

Sort `temps` alone, and nothing says which name belongs to each temperature. The name can't be used to look the temperature up, because two cities may share a name.

The position can. Position `i` leads to both `names[i]` and `temps[i]`, and no two cities share one. So leave both lists alone, and rank the positions by their temperatures.

The picture below runs this on the first example, with `k = 3`. Watch the two lists at the top: they never move.

<figure data-figure="ranking"></figure>

In code, the sort gets the numbers 0 to n - 1, and a rule that compares `temps` at those positions. Ask for the highest first, since most sorts start from the lowest.

### Why it is correct

Any city after the first `k` has at least `k` hotter cities before it, so it can't be in the answer. Each of the first `k` has fewer than `k` hotter ones, so it must be. No two temperatures are equal, so there is never a tie to settle.

Reading the ranking from its start also gives the order the question asks for. Nothing has to be sorted again.

### The trap: the right cities, the wrong order

It is easy to choose the right cities and then list them as they stand in the input. The picture below does that on the test `input-order-trap`.

<figure data-figure="input-order"></figure>

The first example would catch this too: its answer is lima, delhi, cairo, but the input has cairo before delhi.

### Cost

Sorting `n` positions takes O(n log n) time. That is about 1.7 million comparisons for 100,000 cities, whatever `k` is. Reading `k` names adds O(k). The ranking holds every position, so the space is O(n).

When `k` is small, ranking every city is more than we need. A min-heap can hold only the `k` hottest cities so far, with the coolest of them on top. A hotter city replaces that one. This takes O(n log k) time and O(k) space, and the `k` cities still have to be put in order at the end. Here the plain sort is fast enough, and shorter to write.
