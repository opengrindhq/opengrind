## Read three values, compare once

The tree always has three nodes, so there is nothing to search for. The hard part is answering exactly what was asked. Both children count, and the test is equal, not at least.

There is no slower way worth writing first. Every correct answer has to read all three numbers, because changing any one of them can change the answer. So the simplest way is already the fastest, and nothing needs saving.

Add the left child and the right child to get the total. Then ask whether the top node holds the same number. The picture below does this for the first example.

<figure data-figure="add-and-compare"></figure>

Numbers can be negative, and the same steps still work. In the second example, watch why a left child that is already too big doesn't settle the answer.

<figure data-figure="negative-child"></figure>

### Why it is correct

The code follows the question word for word: add the two children, then return whether the top node equals the total. There are no other nodes to forget. No number needs a rule of its own either. A child that holds 0 adds nothing, and a negative child takes something away.

### Two checks that look right

**The left child only.** This check compares the top node with the left child and stops. The picture shows it on `[6, 3, 3]`, where the right child is the missing half.

<figure data-figure="left-short"></figure>

It fails the other way too. For `[11, 11, 11]` it returns `true`, because the top node equals the left child. The total is 22, so the answer is `false`.

**At least instead of equal.** This check adds both children, then asks whether the top node is at least the total. It never misses a match, so it is easy to trust. The picture shows a miss that it lets through, `[9, 3, 1]`.

<figure data-figure="bigger-top"></figure>

It returns `true` for every top node that is too big. Only a top node smaller than the total makes it return `false`.

### Cost

The code reads three numbers, adds once and compares once, whatever the numbers are. That is O(1) time. It stores nothing that grows, so it uses O(1) space.
