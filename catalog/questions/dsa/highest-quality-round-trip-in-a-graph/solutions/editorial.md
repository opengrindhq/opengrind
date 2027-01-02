## Write out every trip and score it

A trip may come back through the same node, and sometimes it must. After a dead end, the only way home is the road you came by. So we can't find the best trip by visiting each node once.

But trips are short. Every road takes at least 10 seconds, and a trip has at most 100. So no trip crosses more than ten roads, and we can try them all.

The simplest way is to keep a list of trips, each written out node by node. Start with the trip that stays at node 0. Read the list from the top. For each trip, add every trip that is one road longer and still fits.

A trip that ends at node 0 is a round trip. Put its nodes in a set, a collection that keeps each item once, and add up their values.

The picture below reads the list for the fourth example. Watch the score column: a trip that doesn't end at home scores 0.

<figure data-figure="every-trip"></figure>

Nothing is missed, because every longer trip is made from a shorter one that also fits.

Call the largest number of roads in a trip `k`, which is `max_time / 10` rounded down. At most four roads leave a node, so there are at most about `4^k` trips. Writing out or scoring one takes up to `k` steps. That is O(n + m + k × 4^k) time, where `m` is the number of roads. The list holds every trip at once, so the space is O(n + m + k × 4^k) too.

Both costs hold repeated work. Two trips that start the same way are copied and added up separately.

## Explore every trip within the budget

Most trips are an earlier trip with one more road. So keep a single trip and its running total, and change both a road at a time.

Crossing a road should add the next node's value only if the trip doesn't hold that node yet. So count how many times the trip holds each node. If the count is 0, the node is new and its value is added. If it is higher, the node adds nothing.

When no road fits, back up one road and lower that node's count by one. The trip and its counts are then exactly as they were, ready for the next road. Going deep along one trip and undoing a step to try another is called depth-first search with backtracking.

The picture below runs this on the fourth example. Each step adds one road, after any backing up. Watch the counts: node 1 pays its 8 once, and its value is gone when the trip backs up to the start.

<figure data-figure="one-trip"></figure>

Record the total whenever the trip stands at node 0, then keep going. Coming home is not the end if seconds are left. Here the trip comes home with 13 after 30 seconds, and the best trip goes out again and returns with 16.

### Why it's correct

Every road that fits is tried from every trip, so every round trip within the time is reached. Each one is scored when it stands at node 0. The count tells us whether the trip already holds a node, so its total has each node's value once.

Lowering the count matters as much as raising it. In `wide-gap-times`, the values are 3, 10 and 20. One trip visits node 1, comes home, then reaches node 2 with no time to return. If node 2's count stays at 1 after backing up, the later trip straight to node 2 gets nothing for it. The code returns 13, and the answer is 23.

A simple visited mark that blocks a second visit is wrong too. In `middle-prize`, node 2 is worth 40 and the only way home from it is back through node 1.

### Cost

There are still at most about `4^k` walks, where a walk is any trip so far, home or not. Each call does constant work for each road, and building the road lists takes O(n + m). That is O(n + m + 4^k) time. With `k` at most 10, the limit is under 1.4 million walks. The largest hidden test has about half a million.

Only one trip is held at a time, and it has at most `k` roads. The space is O(n + m), for the road lists and the counts.
