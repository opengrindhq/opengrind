## XOR each element with its right neighbour

Almost every element is needed twice: once for its own position, and once for the position before it. So the thing to watch is that nobody overwrites an element while it is still needed.

First, what does one XOR work out? We could do it by hand. Write both numbers in binary, compare them digit by digit, and put a one wherever they differ. A value up to 10^9 has at most 30 binary digits, so that is 30 comparisons for each pair. For 100,000 elements it comes to about 3 million.

The `^` operator compares all the digits at once. That turns 30 small steps into one, and the values are the same.

The picture below shows the second example in binary. Watch the orange columns: they are where the two neighbours differ, and where the new value has its ones.

<figure data-figure="in-binary"></figure>

Now the array itself. Each new value depends on two original neighbours and nothing else. So we leave `arr` alone and write every result into a new array, `out`. In the next picture, notice that each element in the middle is read in two steps, and it still holds its original value the second time.

<figure data-figure="pairs"></figure>

There is nothing faster to look for. Changing any element changes the answer, so every element has to be read at least once.

### Why it's correct

For each position before the last, the code does exactly what the statement asks: it XORs the original element with the original one after it. Both are still in `arr`, because the code only writes to `out`. The last element has no neighbour after it, so it is copied.

Two cases need no special code. Equal neighbours give 0, because no digit differs. An array of one element has no pairs, so the loop doesn't run and only the copy happens: `[42]` gives `[42]`.

### The near miss: overwriting from the right

You could skip the new array and write into the one you have. Then the direction matters. Going from the right, each step reads a neighbour that the step before has just overwritten. Step through the picture below. At its second step, the code reads 11. That is the right final value there, but the XOR needed the original 2.

<figure data-figure="from-the-right"></figure>

The first value it writes is right, so two elements are too few to show the bug. Three can: `[1, 2, 3]` gives `[0, 1, 3]` instead of `[3, 1, 3]`.

Going from the left works. The old value at position `i` is needed only by positions `i - 1` and `i`, and position `i - 1` is already finished. This changes the caller's array, so ask before you do it.

The other slip is to forget the last element. The last position then never gets its value. `[42]` must give `[42]`, so the test `single` catches it.

### Cost

There is one XOR for each pair of neighbours, so the time is O(n). The new array holds n values, so the space is O(n). Overwriting `arr` from the left would need only O(1) extra space.
