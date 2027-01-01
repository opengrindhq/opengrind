## Remove the smallest one at a time

The list isn't in order, so the next value to delete could be anywhere. The simplest plan is to do what the question says: delete the smallest value, count one operation, and look again.

We need the smallest value quickly, many times over. A **min-heap** does that. It is a structure that always keeps its smallest value at the front, and after a deletion it brings the next smallest there.

The picture below runs this on the last example, with `k = 5`. Watch the front of the heap. While it is below the line, we have to go on.

<figure data-figure="smallest-first"></figure>

When the front value reaches `k`, every other value left is at least as big, so we can stop. And we never stop too early: as long as the front is below `k`, the list isn't finished.

Building the heap costs no more than the deletions can. Each deletion takes O(log n), and there are at most `n` of them, so the total is O(n log n). The heap holds a copy of the list, so it uses O(n) space.

That is fast enough for 50 values. But look at which columns were crossed out: exactly the ones below the line. We did all that work to delete them smallest first, and the question never asks for the order.

## Count the values below k

The deletions always take the smallest value, but we only return how many there are. So ask each value one thing: will it have to go?

- **A value below `k` must go.** It can't be in the final list, and one operation deletes exactly one value. It costs one operation.
- **A value of at least `k` never goes.** While any value below `k` is left, that one is smaller, so it is deleted first. Once none is left, we stop.

So the answer is the number of values below `k`. One walk over the list finds it. The picture below asks each value in list order.

<figure data-figure="one-walk"></figure>

The heap deleted 1, then 2, then 3. The walk met 3, then 1, then 2. The order differs, but the values are the same three, so the count is the same.

### The trap at k itself

A value equal to `k` is already "at least `k`", so it stays. The comparison must be `<`, not `<=`. On `nums = [5, 10, 3, 10]` with `k = 10`, using `<=` counts both 10s and returns 4. The answer is 2.

Repeated values need no special care. Each copy below `k` takes its own operation, and the walk meets each copy once.

### Cost

Each value is compared with `k` once, so this is O(n) time. Only the count is stored, so it is O(1) space. Sorting the list first would also work, but it costs O(n log n) and gains nothing.
