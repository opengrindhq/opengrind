## Look for every value again after each operation

We can't choose what to take. Each operation removes the last element, whatever it is. So the only thing to work out is when to stop.

The plainest way is to do what the question says. Take an element, add it to the collection, then check the collection. Search it for 1, then for 2, and so on up to `k`. If nothing is missing, return the number of operations so far.

The picture below runs this on the fourth example, `nums = [3, 1, 2, 5, 2, 3]` with `k = 3`. Watch the middle column of the table, which holds everything that is searched at each step.

<figure data-figure="recheck"></figure>

The answer is right because we check after every operation. The first time nothing is missing must be the earliest time.

The waste is in the searching. Each operation adds one element, yet we read the old ones again. With `n` elements there are up to `n` operations. Each one looks for `k` values in a list of up to `n` elements. That is O(n² · k) time, and O(n + k) space for the two lists.

With at most 50 elements this still runs quickly. It would not on a long list.

## Scan from the end until every value is seen

One new element can change the missing values in only one way: it can remove itself from them. So we never need to search the old elements again.

Keep a set of the values still needed, starting with 1 to `k`. A set can look up or remove a value in about constant time. For each element from the end, count one operation and remove its value from the set. When the set is empty, return the count.

The picture below runs this on the same example. Watch the values at the bottom: each is crossed off once. The 5 and the second 2 turn grey: they change nothing there, but both are counted.

<figure data-figure="cross-off"></figure>

### Why it's correct

After each operation, the set holds exactly the values from 1 to `k` that we haven't taken yet. It becomes empty on the operation that finds the last one. Stopping any earlier would leave that value out. Stopping later would waste operations.

### The trap

It is tempting to drop the set and count the elements that are at most `k`, stopping when the count reaches `k`. A repeat breaks this. On `nums = [1, 2, 2, 2]` with `k = 2`, the first two operations both take a 2. The count says 2, but we hold no 1. The answer is 4.

Removing a value from a set is safe here, because removing it a second time does nothing.

### Cost

Building the set takes `k` steps. Each element is then looked up once, for at most `n` lookups. Since `k` is never more than `n`, that is O(n) time. The set holds at most `k` values, so the space is O(k).
