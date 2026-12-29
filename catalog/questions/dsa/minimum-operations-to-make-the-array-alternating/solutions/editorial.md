## Try every pair of values

Two choices decide everything: the value the even positions end on, and the value the odd positions end on. The two groups never share a position, so each can be costed on its own.

Say a group has `size` positions, and `count` of them already hold the value we want. The rest must change, so the cost is `size - count`. Counting how often each value appears gives the cost of every choice.

The picture below does this for the third example. Watch the last column: the more copies a value has, the fewer changes it needs.

<figure data-figure="group-cost"></figure>

In both groups, 20 is the cheapest. Taking it twice would leave an array of nothing but 20, and that isn't alternating. The two choices have to differ.

So try every pair of one even value and one odd value. Skip a pair whose values are equal, add the two costs, and keep the smallest sum.

<figure data-figure="all-pairs"></figure>

The answer is 6: even positions become 50 and odd positions become 20. A group that holds just one value, or no numbers at all, gets one more choice: a new value nobody holds, which costs the whole group.

This is correct but can be slow. With 100,000 numbers, each group can hold tens of thousands of different values. That makes over a billion pairs. It is O(n²) time in the worst case and O(n) space for the counts.

## Keep the two most common values at each parity

A clash is the only reason to give up a group's best value. The other group ends on a single value, so it can block only one of ours. If we hold two, one of them is always free.

That rules out most of the grid. Rank a group's values by how many copies it holds. The third, or any after it, has no more copies than the first two, and at least one of those two is allowed. Swapping to that one never costs more. The picture below drops those values.

<figure data-figure="keep-two"></figure>

Each group now has two values, so there are at most four pairs. Run the same check on those four.

<figure data-figure="four-pairs"></figure>

### Why we try all four

When both groups want the same value, one must settle for its runner-up. It isn't always the same group. Here the even positions lose one copy by moving from 20 to 50. The odd positions would lose two by moving from 20 to 60. Always letting the odd positions move gives 7 here, not 6. On `limit-mixed`, `[100000, 100000, 1, 100000, 100000]`, it gives 3 when the answer is 2. Trying the four pairs settles it with no special case.

A group may have no runner-up. In `[2, 2]` each group holds only the value 2. The code fills the empty place with `-1` and a count of 0. It stands for any new value: nothing matches it, so the whole group changes. A single number works the same way, with an odd group of size 0.

### Cost

Counting reads each number once, and finding the top two reads each count once. Four pairs are constant work, so this is O(n) time. The counts can hold every number, so it is O(n) space.

The C++ and JavaScript versions sort the counts because it is shorter to write. With many different values that costs O(n log n). The Java version keeps the top two in one pass.
