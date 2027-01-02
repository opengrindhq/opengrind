## Scan even indices

The adding is easy. The care goes into which elements count: the choice depends on where an element sits, never on its value.

The plainest way is to visit every index and ask whether it is even. An index is even when dividing it by 2 leaves nothing over, which is `i % 2 == 0` in code. If it is even, add the element. If not, move on.

That is correct. For 100,000 elements it asks the question 100,000 times, and half the time the answer is no. So it takes O(n) time and O(1) space.

### Skip the question

Even and odd indices take turns: 0 is even, 1 is odd, 2 is even. So from any even index, the next even one is always two places on. We never have to ask. Start at index 0 and jump two places at a time, adding each element we land on.

The picture below runs this on the first example. Watch the crossed-out elements: each jump passes over exactly one.

<figure data-figure="even-only"></figure>

This visits half as many indices and needs no test for even. That is a small saving, not a faster kind of solution: twice the elements still means twice the work. The gain is a shorter loop with less to get wrong.

### Why it's correct

Index 0 is even, and adding 2 to an even number gives an even number. So we never land on an odd index. The only index we jump over is the one in between, and it is odd. So no even index is missed, and each one is added once.

### Where to stop

The loop goes on while `i < nums.length`. That one test covers both kinds of array:

- **An odd number of elements.** The last index is even, as in the first example, and the loop adds it.
- **An even number of elements.** The last index is odd. In `[7, 4, -2, 9]` we add 7 and -2, and the next jump goes from index 2 past the end. The 9 is never added, and the answer is 5.

A common slip is to stop at `nums.length - 1`, because that is the last index. The picture below runs that version on seven elements, so the last index is 6.

<figure data-figure="stops-short"></figure>

It returns 18, but the answer is 32. With an even number of elements the slip does no harm, so a test such as `[10, -6]` won't show it. With one element, the loop never runs and returns 0.

### Other ways to get it wrong

**Testing the element, not the index.** In the first example the even elements are 8 and 2, which add up to 10. The answer is 15, because the 5 at index 0 counts too.

**Starting at index 1.** That adds the elements at odd indices. For `[1, 100, 2, 100, 3]` it gives 200, and the answer is 6.

### Cost

We do one addition for each even index, which is about half the array. That grows in step with the array's length `n`, so the time is O(n). It can't be less, because every element at an even index can change the answer.

We store only `total` and `i`, so the extra space is O(1). At most 50,000 elements are added, each at most 10,000 in size. So the total stays within 500 million of zero and fits in a 32-bit integer.
