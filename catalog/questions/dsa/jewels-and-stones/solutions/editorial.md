## Search the jewels text for each stone

Every stone asks the same kind of question: is this letter one of the jewels? The answer sits somewhere in `jewels`, but we don't know where, or whether it is there at all.

The simplest way is to look. Take one stone and compare it with the jewels from left to right. If one matches, add one to the count and stop. If none does, the stone is not a jewel.

The picture below walks the fourth example, `jewels = "bTkR"` and `stones = "RtRxb"`. The grid has a cell for every stone and jewel that could be compared. Watch the two R stones: the second search repeats every comparison of the first.

<figure data-figure="search-each"></figure>

It is correct, because a stone is only given up after every jewel has been compared with it. At 50 letters each, that is at most 2,500 comparisons, which is quick.

Still, the work grows with the two lengths multiplied: O(J × S) time, where J is the number of jewels and S the number of stones. It takes O(1) space. We walk along the same jewels for every stone, and the jewels never change.

## Put the jewels in a set, then check each stone

Because the jewels never change, we can prepare them once. Put each one in a set, a collection that can tell you whether it holds a value without walking through everything in it.

Then walk the stones. For each one, ask the set whether it holds that letter. If so, add one to the count.

The picture below runs this on the same strings. The first four steps only fill the set. Then watch the grid: each lookup settles a whole row, whether the stone is a jewel or not.

<figure data-figure="ask-the-set"></figure>

A set like this finds a value by its hash, a number worked out from the value itself. It is called a hash set.

### Why the count is right

The set holds exactly the letters of `jewels`, so asking it gives the same answer as searching the string. Each stone is asked about once and adds at most one.

Two shortcuts break this:

- **Putting the stones in a set too.** A set keeps one of each letter, so repeated stones vanish. On `jewels = "xy"` and `stones = "xxxy"` that gives 2, but four stones are jewels.
- **Lower-casing both strings.** That turns `A` into `a`, two different types here. On `jewels = "a"` and `stones = "AAa"` it gives 3, but only the last stone is a jewel.

### Cost

Each jewel is added once and each stone is looked up once. Both take constant time on average, so the total is O(J + S) time. The set holds one entry for each jewel, so it is O(J) space. With only English letters, that is never more than 52 entries.
