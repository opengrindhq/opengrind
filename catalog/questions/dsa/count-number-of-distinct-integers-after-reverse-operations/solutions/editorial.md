## Build the list and scan it

The hard part is small: when are two entries of the final list the same integer? After reversing, `10` and `1` both give `1`. Repeats can come from the numbers, from the reverses, or from one of each.

First we need each reverse as a number. Take the last digit with `rest % 10`. Multiply the reverse so far by 10 to make room, then add the digit. The picture below does this for the fourth example.

<figure data-figure="take-digits"></figure>

Look at what happens to the 0 in `120`. It is taken first, so the reverse is still 0 and nothing changes. Leading zeros disappear without any special case.

Now build the final list: the numbers, then their reverses. To count different values, count only the first copy of each. For each number, look back from the front of the list for an equal one.

<figure data-figure="first-copies"></figure>

This is correct, because every value has exactly one first copy. But a value that is new gets compared with everything before it. A list of 100,000 numbers grows to 200,000, which can mean about 20 billion comparisons. That is O(n²) time. The longer list takes O(n) space.

## Put each number and its reverse in a set

We never needed to know where the earlier copy was, only whether there was one. A hash set answers that in about constant time. It stores each value once, and adding a value it already holds changes nothing.

So add each number and its reverse to one set. The answer is the set's size. The picture below runs the same example; watch what gets crossed out.

<figure data-figure="into-the-set"></figure>

The step for `21` shows why one set must hold both kinds. `21` is in the list, but it had already arrived as the reverse of `120`. Counting the numbers and the reverses apart would count it twice.

### Why it's correct

The final list holds the original numbers and one reverse for each, and nothing else. We add exactly those values. The set keeps one copy of each, so its size is the number of different integers.

Two mistakes break this:

- **Keeping the reverse as text.** Text keeps the leading zero, so `10` reverses to `"01"`, which is not `"1"`. On `nums = [1, 10]` that counts 3, but the answer is 2. If you reverse the text, turn it back into an integer before adding it.
- **Reversing the added numbers too.** On `nums = [3400, 7]`, `3400` gives `43`. Reversing that again gives `34`, which is not in the final list. The count becomes 4, but the answer is 3.

### Cost

Reversing a number takes one step per digit, and the largest allowed number has 7 digits. With `M` as the largest value, that is O(n log M) time, because a number up to `M` has about log M digits. The set holds at most two values per number, so it takes O(n) space.
