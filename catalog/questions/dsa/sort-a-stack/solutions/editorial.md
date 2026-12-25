## Set the top aside, sort the rest, put it back

A stack shows us only its top. The largest value may be anywhere under it, and we have no loop and no second stack to help us look.

Say we take the top value off and hold it. What is left is the same problem with one value fewer, so the same function can sort it. Keep going and the stack runs out, and an empty stack is already sorted. This is recursion: a function that calls itself on a smaller input.

The picture below takes the fourth example apart. Watch the row on the right. Each waiting call holds one value, so the calls themselves are our storage.

<figure data-figure="take-apart"></figure>

Now each call has to put its value back into a sorted stack. A sorted stack has its smallest value on top. So every value smaller than the held one sits at the top, together, and the right place is just under them. The picture below shows where 7 goes.

<figure data-figure="where-it-goes"></figure>

To get there, compare the held value with the top:

- If the stack is empty, or the top is at least as large, push the value.
- If the top is smaller, take it off and insert the value into what remains. Then push the old top back.

The second case is recursion again, in a helper called `insert_sorted`. The picture below runs every insert. Watch 7 at the end: it goes under 2 and 5, and stops on 8.

<figure data-figure="put-back"></figure>

Sorting by placing each value into an already sorted part is called insertion sort. Here it is done with recursion in place of loops.

### Why it's correct

The stack is sorted before each insert, starting from empty. An insert lifts off only values smaller than the held one, so they belong above it. The value it stops on is at least as large, and so is everything below that. The lifted values go back in their old order, so the stack is sorted again.

Equal values need no special care. The insert stops on an equal top and pushes there.

### The near miss

It is tempting to compare with the top once, swap if needed, and stop. That works while a value has at most one smaller value to pass. The picture below runs it on 1, 2, 3.

<figure data-figure="one-swap"></figure>

3 has two values to pass, and it passes only one. The insert has to keep going until the value fits.

### Cost

There are `n` inserts, and each may lift off every value already in the stack. When the values grow toward the top, that is 0 + 1 + 2 + … lifts, or 4,950 for 100 values. So the time is O(n²).

Each waiting call holds one value, and at most `n + 1` calls wait or run at once. That is O(n) space, all of it in the calls.
