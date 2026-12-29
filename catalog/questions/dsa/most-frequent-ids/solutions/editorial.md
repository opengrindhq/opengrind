## Count the IDs again after each step

A step changes the count of one ID. But the report is about all of them, and it can go down as well as up.

The simplest way keeps a hash map from each ID to its count. After a step, change one count, then read all of them and take the largest. The picture below runs the fourth example. Watch how little of each row is new.

<figure data-figure="recount"></figure>

It is correct, because every count is read every time. The cost is the reading. With `d` different IDs, `n` steps take O(n × d) time, and the map takes O(d) space. If 100,000 steps each bring a new ID, that is about 5 billion reads.

### One number is not enough

It is tempting to keep only the largest count seen so far. That works while counts grow. The picture below runs it on a test where the leading ID loses its copies.

<figure data-figure="best-ever"></figure>

So we need more than the largest count. We need the next largest to be ready when the leader falls.

## Keep counts in a max tree over the IDs

Split the IDs into two halves, and keep the largest count of each half. The report is the larger of the two. Now change one count in the right half. The left half's largest can't have changed, so half the work is saved.

Do the same inside each half, and again inside each quarter, down to single IDs. That makes a tree. Each box holds one ID's count, and each circle holds the larger of the two places it joins. The last circle, the root, holds the report.

Each count belongs to only one circle on each level. So a step changes one box, then works out only the circles between it and the root.

The picture below runs the same example. It shows the corner of the tree over IDs 0 to 7. The root is drawn on the left. Every other box is empty, so the circles past this corner just repeat its largest count. Watch the last two steps, where the leading ID loses copies and another takes over.

<figure data-figure="one-path"></figure>

This is a segment tree: a tree where each node sums up one range, here by its largest count.

In the code, the tree is one list called `best`. The box of ID `x` is at place `size + x`. The two places joined by `node` are `2 * node` and `2 * node + 1`, so one step toward the root is `node // 2`. The root is place 1. Python uses a map in place of the list, so only the places a step reaches are stored.

### Why it's correct

After each step, every circle again holds the larger of its two places. The circles on the path were just worked out, starting next to the box. The others cover no count that changed. So the root is the largest count of all, or 0 when the collection is empty.

The trap is on that path. A circle must compare both its places again, not just take a new count when it is larger. That shortcut can only raise a circle. On `nums = [1, 2, 1, 2]` with `freq = [2, 3, -1, -2]`, it reports 3 at the end, but the answer is 1.

### Cost

IDs go up to 100,000, and the first power of two above that is 131,072, or 2^17. So each step works out 17 circles. That is O(n log V) time and O(V) space, where V is the number of boxes. For 100,000 steps it is under 2 million circles.

### Another way: a heap

A max-heap gives the largest item fast, but it can't easily change an item in the middle. So after each step, push the ID's new count beside its ID, and leave the old entry in place. Before reporting, look at the top entry. If its count is not that ID's count now, it is out of date, so remove it and look again.

Each entry is pushed once and removed at most once. That is O(n log n) time and O(n) space, and it works for IDs of any size.
