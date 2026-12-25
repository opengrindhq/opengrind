## Check each node against nums as a list

The values in `nums` come in any order, so `nums` alone can't tell us which of them are neighbours. Only the linked list can.

So walk the list. Call a node wanted if its value is in `nums`. Wanted nodes that follow one another are linked, so they form one component. We will call such a stretch a group. The answer is the number of groups.

To know whether a node is wanted, the plain way is to search `nums`. The picture below does that for the first example, and each row of the grid is one search.

<figure data-figure="search"></figure>

The count is right. But five nodes needed 12 comparisons, and a value that isn't in `nums` is compared with all of it. With `n` nodes and `m` values in `nums`, that is O(n × m) time and O(1) extra space. For 10,000 nodes and 5,000 values, it can reach tens of millions of comparisons.

## Count the runs with a set and a flag

First, stop searching. Put `nums` in a hash set, a collection that can say whether it holds a value without looking through the others. Now each node needs one quick lookup.

Next, count each group once. Every group has exactly one first node, so counting first nodes counts the groups. A wanted node is first when the node before it was not wanted, or when it is the head.

We can't look back in a singly linked list, so carry the answer along. A flag, `in_run`, remembers whether the last node was wanted:

- **A wanted node, flag false:** a group starts. Add one, and set the flag to true.
- **A wanted node, flag true:** the same group goes on. The count stays.
- **Any other node:** set the flag to false.

Watch the flag in the picture below. The count changes only when a wanted node arrives and the flag is false.

<figure data-figure="count-starts"></figure>

The groups are 0 → 2, and 3 alone, so the answer is 2.

### The trap: never clearing the flag

The third rule is easy to forget, because an unwanted node seems to need no work. The picture below leaves it out, on the list `0, 1, 2, 3, 4, 5` with `nums = [0, 1, 4, 5]`.

<figure data-figure="never-cleared"></figure>

It returns 1, but the answer is 2. Without the reset, no group after the first is ever counted.

### Why it is correct

When we reach a node, the flag says whether the node before it was wanted. It starts at false, because nothing comes before the head. So we add one at the first node of each group and at no other node.

Close numbers mean nothing here. In the list `3, 0, 4, 1, 2` with `nums = [0, 1]`, the 4 sits between 0 and 1, so they are two components.

### Cost

Building the set takes O(m) time, and the walk does one lookup per node, O(1) on average. Since `m` is at most `n`, the total is O(n) time. The set holds `m` values, so the extra space is O(m).
