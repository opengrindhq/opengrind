## Test each number against two numbers

A number is a right answer when the list holds a smaller number and a larger one. Those two can be anywhere in the list.

The direct way is to search for them. Take a number, compare it with the whole list, and return it if both turn up. Otherwise try the next number. Only the smallest and the largest number can fail, so with three or more numbers, one of the first three tried passes. That is at most three searches, about 300 comparisons for 100 numbers. The time is already O(n).

**We only need two numbers to test against: the smallest and the largest.** Call them `low` and `high`. If anything is smaller than `x`, the smallest number is. If anything is larger than `x`, the largest number is. This doesn't make the time any better than O(n). It swaps each search for one short test.

So find those two first. Then walk the list and return the first `x` with `low < x < high`. The picture below does this for `[9, 3, 6, 5, 7]`. Watch where each bar ends.

<figure data-figure="between"></figure>

If the walk reaches the end, no number passed, so the answer is `-1`. That is what happens with two numbers, such as `[3, 9]`.

<figure data-figure="nothing-between"></figure>

### Why it's correct

If `x` passes the test, `low` is smaller and `high` is larger. Both are in the list, so `x` is neither the smallest nor the largest.

If `x` fails, it equals `low` or `high`, since no number lies outside them. So it must not be returned. We test every number until one passes, so we never miss an answer.

With one number, `low` and `high` are the same, nothing fits between them, and the answer is `-1`.

### Where it goes wrong

It is tempting to drop the first and the last number, as if the list were sorted. The test `min-inside-trap` shows why that fails.

<figure data-figure="ends-dropped"></figure>

Another idea is to sort and take the middle. With three or more numbers that is right, only slower: sorting takes O(n log n). With one or two numbers it returns the smallest or the largest. The picture shows `[3, 9]` again, the test `pair-trap`.

<figure data-figure="middle-pick"></figure>

Writing `<=` in place of `<` lets the smallest and the largest pass. On the second example, `[4, 8]`, that returns 4.

### Cost

Finding `low` and `high` takes one or two passes, and the walk takes at most one more. The time is O(n). We keep two numbers, so the space is O(1).

### You can stop at three numbers

All the numbers are different. So among any three of them, one is strictly between the other two. It has a smaller and a larger number in the list, whatever the rest holds.

With three or more numbers, look at the first three and return the one that is neither the smallest nor the largest of them. With fewer, return `-1`. That is O(1) time. For 100 numbers you won't notice the difference, but it is a good answer when an interviewer asks for less work.
