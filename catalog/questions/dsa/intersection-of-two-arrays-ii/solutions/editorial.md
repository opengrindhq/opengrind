## Match and remove

Finding a shared value is easy. The hard part is the repeats: a copy that has been matched can't be matched again.

So treat `nums2` as a pool of copies, and use each copy up.

1. Copy `nums2` into a list called `pool`.
2. For each value of `nums1`, look along the pool for a match.
3. If there is one, take it out and add the value to the answer.
4. If there is none, move on.

The picture below runs this on the fourth example, `nums1 = [40, 70, 40, 20]` and `nums2 = [40, 90, 40, 40, 70]`. Watch the pool get shorter, and the last value find nothing.

<figure data-figure="remove"></figure>

It is correct, because every match uses one copy from each list. A value stops matching when the list with fewer copies runs out. That is the smaller of its two counts.

The search is the slow part. With `n` values in `nums1` and `m` in `nums2`, each value may look along the whole pool. That is O(n × m) time. The pool is a copy of `nums2`, so it takes O(m) space.

## Count and spend

The search looks for one particular place in the pool. But one 40 is as good as another. We never need to know where a copy is, only how many are left.

So keep a count for each value instead of a pool. This time the counts come from `nums1`, and `nums2` spends them. The task treats both lists the same, so either one can be counted.

1. Read `nums1`, and add one to the count of each value.
2. Read `nums2`. If a value's count is above zero, take one off and add the value to the answer.
3. If its count is zero, or it has none, leave it out.

The picture below runs this on the same two lists. Watch the count for 40 go up to two, then down to zero. The third 40 of `nums2` finds nothing left.

<figure data-figure="spend"></figure>

The answer comes out in a different order from the first approach. The task allows any order.

### Why it is correct

At every moment, a count is how many copies in `nums1` are still unmatched. Above zero, there is a copy to match. At zero, every copy is used, and nothing in `nums2` can bring one back. So each value is returned until one list runs out of it, which is the smaller of its two counts.

### The trap: the value is there, but how often?

It is tempting to put both lists in sets and keep what they share. The next picture does that on the same two lists.

<figure data-figure="sets"></figure>

The sets return 40 once, but it should come back twice. The hidden test `both-sides-repeat` catches this mistake.

The opposite mistake is to return a value every time it is found, without taking one off. Then one copy is matched again and again. With `nums1 = [8, 3]` and `nums2 = [8, 8, 8]`, it returns three 8s instead of one.

### Cost

Each list is read once, and each count takes constant time on average to find and change. That is O(n + m) time. There is one count for each different value of `nums1`, so the extra space is O(n), not counting the answer.

The counts live in a hash map, which goes straight from a value to its count. Counting how many there are of each value is called a frequency count.
