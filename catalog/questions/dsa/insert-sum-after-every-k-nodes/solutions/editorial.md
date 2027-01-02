## Copy the values and build a new list

Adding up a group is easy. The care goes into where each group starts and ends, because the list grows while we work on it.

One way around that is to leave the list alone. Copy its values into an array. A group is then the `k` values from position 0, the next `k` after them, and so on. Write each group into a second array, followed by its sum. At the end, build a new list from the second array.

The picture below does this for the last example, where `k` is 3. Watch the last brace: it covers only the two values that are left.

<figure data-figure="cut-groups"></figure>

This is correct. Groups are cut from the copied values only, so a sum can never end up inside a later group.

Each value is copied, added and written a fixed number of times, so it takes O(n) time. But it stores every value twice more and makes a whole new list. That is O(n) space. The list already holds every value in the right order, and only the sums are missing.

## Single pass with a running total

To write a group's sum, we don't need its values again. We need their total and how many there were. Both can be kept up to date while walking the list, so no copy is needed.

Keep two numbers for the current group: `count` and `total`. Each node adds 1 to `count` and its value to `total`. When `count` reaches `k`, insert a node holding `total` right after the current one. Then set both back to 0.

The picture below walks the same example. The orange nodes are the ones added to the current group. Each time a group fills up, `count` and `total` drop to 0, and the orange starts again on the next node.

<figure data-figure="grow-group"></figure>

### The new node must not be counted

Before changing any link, the code saves the next original node in `nxt`. The new node points at `nxt`, and the walk goes on from `nxt` too. So the walk steps past every node it adds, and a sum never joins a group.

### The last group

The loop adds a node only when a group is full. If the walk ends with `count` above 0, a shorter group is waiting. `last` is the tail of the list, so that group's sum goes after it. If `count` is 0, the last group was full and already has its sum. An empty list also ends with `count` at 0, so nothing is added.

### Why both go back to 0

`total` must hold this group and nothing else. If only `count` is reset, the next sum still includes the groups before it. The picture below makes that slip on `[1, 2, 3, 4]` with `k = 2`.

<figure data-figure="total-carried"></figure>

The second new node should hold 7, but it gets 10.

### Cost

Each original node is visited once, with constant work, so the time is O(n). The size of `k` doesn't matter. Besides the new nodes the answer needs, we keep two numbers and a few links, which is O(1) extra space.

The largest possible total is 500,000 × 1,000, which is 500 million. That fits in a 32-bit integer.
