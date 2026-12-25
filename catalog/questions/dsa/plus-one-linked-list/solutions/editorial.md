## Find the last digit that is not nine

Adding one starts at the last digit, but a linked list only leads forward. When you reach the end, you can't step back to change the digits before it.

You could reverse the list, add the one, and reverse it back. That works in O(n) time and O(1) space, but it changes every link twice. Copying the digits into an array also works, at the cost of O(n) space. First ask which digits change at all.

Add one on paper. A digit below nine takes the one, and the work stops there. A nine turns to zero and passes a one to the left. This passing is called a carry. The picture below shows where it stops for 29599.

<figure data-figure="which-change"></figure>

So only the nines at the end change, and the digit just before them. That digit is the last one that is not nine. **Find it, add one to it, and write zero in every node after it.** None of that needs a step backwards.

One walk from the head finds it. Whenever a node is not nine, remember it in place of the one before. Whatever is remembered at the end is the last.

The number may be all nines, and then no digit can take the one. So put a dummy node in front of the head, holding 0. It leaves the number the same, and it is not nine, so there is always a node to remember.

The picture below runs this on 29599. Watch the green box: it moves only when the walk meets a digit that is not nine.

<figure data-figure="one-walk"></figure>

The first nine turned gray when the walk reached the 5. The 5 stops the one, so nothing to its left can change.

### When every digit is nine

Now run it on 99. The green box never leaves the dummy, so the dummy takes the one.

<figure data-figure="all-nines"></figure>

The dummy now holds 1, and it is the first digit of the answer. So return the list from the dummy when it holds 1. Otherwise return the list after it, because an answer can't start with 0.

### Why it's correct

Every node after the remembered one is nine, so each becomes zero and passes the one left. The remembered digit is at most 8, so it takes the one and still fits in a node. Nothing is passed further, so the digits before it stay the same.

Two near misses break this:

- **Passing the one only one place.** On 199, the last nine passes to the middle nine, which then holds 10. The answer is 200.
- **Always dropping the dummy.** On 99, that returns 00. The answer is 100.

Turning the list into one integer is also risky. A list of 100 digits is far too big for a 64-bit integer.

### Cost

The first walk visits every node once. The second visits only the nodes after the remembered one. That is O(n) time for `n` digits. The dummy and two variables are all we add, so it is O(1) space.
