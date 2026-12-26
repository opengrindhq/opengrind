## Try every target

The final value isn't given, so we have to choose it ourselves. Call it the target.

First, what does one target cost? An element equal to the target costs nothing. Any other element costs exactly one operation, because adding or subtracting the difference reaches any value. Multiplying and dividing never do better.

So the cost of a target is the number of elements that differ from it. It can't be less, because one operation changes only one element.

The simplest way is to try each different value in the array and keep the smallest cost. A target that isn't in the array would cost all `n` operations, so it never helps.

The picture below does this on the first example, `[4, 4, 9, 4, 1]`. Watch how the orange and green cells share each row of the grid.

<figure data-figure="every-target"></figure>

This is correct, but every target reads the whole array again. With `d` different values that takes O(n × d) time. When all 100,000 values differ, it is 10 billion reads, which is too slow. The set of values takes O(d) space.

## Read once, then subtract

Every element is either kept or changed, so for any target, changed = `n` − kept. The cheapest target is therefore the value with the most copies. We don't need a full read for each target. We only need one number: the highest count.

A hash map stores a count under each value and finds it in one step on average. Read the array once. Add 1 to the count of each element, and remember the highest count seen.

The picture below runs this on the same example. Watch the green row: it is the part of the array we would keep.

<figure data-figure="one-pass"></figure>

### Why it is correct

After the pass, every count is exact. Keeping a value with the highest count leaves the fewest elements to change, and each of those takes exactly one operation.

If two values share the highest count, either can be the target, but not both. In `[1, 1, 2, 2, 3]` the highest count is 2, so the answer is 5 − 2 = 3. If all elements are equal, the highest count is `n` and the answer is 0.

### Two tempting shortcuts

**Use the first element as the target.** The first value may have few copies.

<figure data-figure="first-as-target"></figure>

**Return the number of different values minus one.** That charges one operation for a value, however many copies it has.

<figure data-figure="values-not-copies"></figure>

### Cost

Each element is read once, and updating its count takes one step on average. That is O(n) time. The map holds one count for each different value, at most `n` of them, so it takes O(n) space.
