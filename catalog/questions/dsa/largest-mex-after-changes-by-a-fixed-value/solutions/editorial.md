## Count each group

Any element can move, in either direction, as often as we like. So which element should become 0, which should become 1, and when are we stuck?

To reach a large MEX, we must make 0, then 1, then 2, with no gap. Call these numbers the targets. Each element can make only one target.

### The slow way

Take the targets in order. For each one, scan the array for an unused element that can become it. The difference between the two must be a multiple of `value`. Stop at the first target that finds nobody.

This is correct, but each target may scan the whole array. With 100,000 elements and as many targets, that is billions of checks, or O(n²) time.

### Only the group matters

Adding or subtracting `value` never changes how far an element sits above the multiple of `value` just below it. With `value = 3`, 4 is 1 more than 3. It can become 1, 4 or 7, but never 0 or 2. A negative element works the same way: -1 is 2 more than -3, so it can become 2 or 5.

So put the elements in groups by that distance, from 0 to `value - 1`. The picture below does this for the first example. Watch the two rows labelled 2: they turn blue at the same targets as -1.

<figure data-figure="join-groups"></figure>

Elements in one group can do exactly the same jobs. So we keep only the size of each group, and no target needs a scan. The distance has a standard name, the remainder, and `%` computes it.

### Make the targets in order

A target has a group too. With `value = 3`, target 3 is a multiple of 3, so only an element from group 0 can make it. In general, target `k` needs group `k % value`. If that group has one, use it up and move on. If the group is empty, `k` is the answer.

<figure data-figure="make-targets"></figure>

Targets 0 and 3 both need group 0, and 9 is its only element. That is why an element must be used up.

When `value` is 1 there is one group, and every target asks it.

<figure data-figure="one-group"></figure>

### Why it's correct

Any element of the right group will do, because all of them can become the same targets. So picking one never hurts a later target.

Suppose we stop at `k`. Every element of its group already makes a smaller target, and those targets accept no other group. Making `k` as well needs one more element than the group has. So no choice reaches a larger MEX. Taking what works now and never going back, as we do here, is called a greedy method.

### The trap: negative elements

It is tempting to drop the minus sign first. On `nums = [-4, 0, 1]` with `value = 3`, that puts -4 in the wrong group.

<figure data-figure="drop-sign"></figure>

The code has the same trap. In C++, Java and JavaScript, `-4 % 3` is -1, which is no group at all. Adding `value` and taking `% value` again gives 2. Python's `%` already does.

### Cost

Counting visits each element once. Each target made uses up one element, so the second loop runs at most `n` times. Setting up the counts takes `value` steps. That is O(n + value) time, and O(value) space for the counts.
