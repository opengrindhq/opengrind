## Line up a shifted copy

Each flag compares two numbers, but they sit at different positions. So the work here is in reading the right pair each time.

One way is to put the two numbers in the same column. Copy `nums` with every element moved one place to the right. Now position `i` of the copy, `shifted`, holds the element that comes just before `nums[i]`.

The picture below walks the first example. Compare the blue box with the orange box under it.

<figure data-figure="line-up"></figure>

The first column is special. Nothing comes before the first element, so its flag is 1 without any comparison. The first box of the copy is only a filler, and the code never reads it.

This is correct, and it takes O(n) time. It reads the array once to make the copy and once to compare. But the copy holds another `n` numbers, so it uses O(n) space beyond the answer.

## Compare each element with the one before

Every number in the copy is already in `nums`, one place to the left. So we don't need the copy. While we stand at position `i`, we can read `nums[i - 1]` directly.

Start the answer with a 1. Then walk from position 1 to the end. At each position, write 1 if the element is larger than the one before it, and 0 if not.

The picture below draws the same example as columns. Watch the top of the blue column against the orange one: a flag is 1 only when we step up.

<figure data-figure="walk"></figure>

### Why it's correct

The rule for a flag names two elements, and the code compares exactly those two. Elements further left play no part. Starting at position 1 means there is always an element before the one we read.

Equal neighbours are where a small slip shows. The rule says larger, so the comparison is `>` and not `>=`. On the test `flat-zeros`, `>=` returns `[1, 1, 1, 1]`, but the answer is `[1, 0, 0, 0]`.

An array of one element needs no special code. The loop doesn't run, and the answer is `[1]`.

### The near miss: comparing with the first element

It is easy to compare every element with `nums[0]` by mistake. The picture below runs that code on `[9, 2, 6, 6, 1, 8, 3]`. The pointer stays on the 9 while the orange box moves along.

<figure data-figure="first-only"></figure>

The 6 after the 2 and the 8 after the 1 are both steps up. Neither is larger than 9, so the wrong code misses both. Its other flags are right, which makes the bug easy to overlook.

### Cost

There is one comparison for each element after the first, so the time is O(n). We can't do better, because the answer itself has `n` values to write. Those `n` flags take O(n) space. Beyond the answer, we keep only a position and a value or two, which is O(1) extra space.
