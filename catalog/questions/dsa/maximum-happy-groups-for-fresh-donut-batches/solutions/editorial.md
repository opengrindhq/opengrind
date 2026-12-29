## Search over the counts of each remainder

The order decides who is happy, and no group is clearly the right one to serve first. With 30 groups there are far too many orders to try them all.

### A tempting rule that fails

A natural shortcut is to serve the groups with the most donuts over a full batch first. The picture below follows that rule with a batch of 6 and groups of 4, 6, 3 and 9. Each line is one batch. Watch where each group's first donut falls.

<figure data-figure="greedy"></figure>

Only one group is happy. The order 6, 3, 9, 4 makes three happy, because 3 and 9 together end exactly at the end of a batch. So what matters is how the groups fit together, and we have to search.

### Only the remainder matters

A group of 9 uses one full batch of 6, then 3 more donuts. For the next group, that is the same as a group of 3. So all we need from a group is its size modulo `batch_size`: the donuts it has over.

A group with none over is special. Serve all of these first. Each one is happy, and the batch is still fresh afterwards. They can't do better, and they change nothing for the others.

The picture below sorts the groups by what they have over.

<figure data-figure="over"></figure>

### Search, and keep each answer

Now try each kind of group next. If the batch is fresh, that group is happy and adds 1. Then the same question remains, with one group fewer.

Different orders often leave the same groups. When they do, the same number of donuts has been handed out, so the open batch stands at the same place too. **The counts of the groups left decide everything that follows.** So solve each set of counts once and keep its answer. This is recursion with memoization, a form of dynamic programming.

Step through the search below. The pair `2, 1` means two groups with 3 over and one with 4 over. The small grid has a box for each pair: go down for the first number and across for the second. Watch the end, where `1, 0` comes back and is read from its box.

<figure data-figure="search"></figure>

### Why nothing is missed

Some group must go next, and the search tries every kind that is left. Two groups with the same remainder are interchangeable, so trying one of them is enough.

The key must say which groups are left, not only how many. With a batch of 5 and `groups = [1, 4, 1, 4]`, a key that holds only the number of groups left returns 1. The answer is 2: serve 1 then 4, twice.

### Cost

Let `b` be the batch size and `P` the number of different sets of counts. At most 8 remainders share 30 groups. The most sets come from spreading the groups evenly, which gives 5⁶ · 4² = 250,000.

Each set tries up to `b - 1` kinds of group. Each try copies the `b` counts and builds a key from them. That is O(b² · P) time. One answer is kept for each set, so space is O(P).
