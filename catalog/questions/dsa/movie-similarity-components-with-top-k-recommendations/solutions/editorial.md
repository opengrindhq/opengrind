## Rescan the group on each query

A recommendation names one movie, but the answer comes from its whole group. And every link can make that group bigger.

The simplest way is to keep only the links. To answer a call, walk the links out from the movie until nothing new turns up. That set is its group. Leave out the movie itself, sort the rest by rating, and return the first `k`.

The picture below runs the fourth example, one call at a time. Watch how many movies each call visits, and compare the last two.

<figure data-figure="rescan"></figure>

It is correct, because the walk reaches exactly the movies that a chain of links joins. But nothing is remembered. The last call visits the same five movies as the one before it.

One call costs O(n + m) time, where `m` is the number of links so far, and a recommendation adds a sort. With 50,000 movies in one group and 50,000 questions, that is billions of visits. The links and the walk take O(n + m) space.

## Group ids with a heap per group, merging the smaller into the larger

A question needs the best few movies of a group, and a group changes only when a link joins two. **So keep each group's movies ready, best in front, and do the work when groups join.**

### Answer from the front of a heap

A heap is a list that always keeps its best entry in front. The rest are in no promised order. Taking the front out brings the next best forward, in O(log n) time.

Give each group a heap of its movies. An entry is a rating and a movie number, so ties go to the smaller number. The Python code stores each rating with a minus, because its heap puts the smallest entry in front.

To answer `recommend(movie, k)`, take entries from the front until `k` movies are chosen. The movie asked about may come out too, and it is not chosen. Then put every entry back.

The picture below shows both questions of the example. Watch the heap shrink from the front and grow back.

<figure data-figure="pops"></figure>

At most `k + 1` entries come out, however big the group is.

Putting them back matters. The next picture runs `reuse-query-trap` in a version that doesn't.

<figure data-figure="lost"></figure>

### Join by moving the fewer movies

Now a link has to turn two heaps into one. Take the entries of one heap and push them into the other. Always empty the smaller heap, so fewer entries move.

We also need to know which heap a movie is in. Each movie points at a parent in its group, and one movie per group is its own parent. That one is the root, and its number names the group. When a group moves, its root points at the other root. This structure is called union-find.

The picture below runs the whole test. Watch which heap moves at each join, and how big the group is after it.

<figure data-figure="joins"></figure>

### Why it is correct

Two movies climb to the same root exactly when a chain of links joins them. Each join moves a whole heap, so a root's heap always holds its whole group. The front is the best entry left, so the entries come out in the order the question asks for.

### Cost

A movie moves only when its group is the smaller one, or the same size. After the move, its group is at least twice as big. A group can double only about 17 times before it holds all 100,000 movies. So each movie moves O(log n) times, and each push costs O(log n).

That makes O(n log² n) time for all the joins together. Emptying the larger heap instead loses this limit. On `chain-stream`, one group grows to 50,001 movies, and nearly all of them would move again for every link.

A recommendation takes O(k log n) time for the entries it takes out and puts back. Each climb to a root is O(log n) at most, because the smaller group always goes under the larger. The parents and the heaps take O(n) space, since every movie is in one heap.
