## AND every pair

Two arrays make far more pairs than they have numbers, and the answer depends on all of them. The plain way works out every one. Two loops take each number of `arr1` with each number of `arr2`, AND them, and XOR the product into a running `result`.

Both operations work on binary digits. AND keeps a bit only where both numbers have it. XOR flips the bits of `result` where the product has a one.

The picture below does this for `arr1 = [14, 11, 8]` and `arr2 = [7, 13, 1]`. Watch how each product keeps only the green places.

<figure data-figure="every-pair"></figure>

This is correct, but two arrays of 100,000 numbers make 10 billion pairs. That is O(n × m) time, far too slow. It keeps only `result`, so the space is O(1).

## Count one bit at a time

AND and XOR never carry from one place to the next. So we can take one bit and forget the others.

When does the answer have that bit? Each product that has it flips it in `result`. Two flips undo each other, so the bit is left only when an **odd** number of pairs have it.

A pair has the bit only when both of its numbers do. So those pairs are the rows with a one crossed with the columns with a one. Their number is one count times the other, and no pair needs to be visited.

In the picture below, each step takes one place. Watch the pairs that are not crossed out: they always form a full block of rows and columns.

<figure data-figure="one-bit"></figure>

Numbers up to a billion have 30 bits. Each bit reads both arrays once, so the time is O((n + m) × 30). Only a few counts are kept, so the space is O(1). The product of the two counts can reach 10 billion, which needs a 64-bit integer.

## XOR each array, then AND the two totals

Look at the table of counts again. We never used a count itself, only whether the product was odd. A product of two counts is odd only when **both counts are odd**.

XOR already keeps track of odd and even. XOR all of `arr1` into one total, `first`. A bit is left in `first` exactly when an odd number of `arr1` has it. Do the same with `arr2` to get `second`. Each total does this for all 30 bits at once.

The answer needs the bits that are odd in both, and that is `first & second`.

<figure data-figure="two-totals"></figure>

### Why it is correct

Take any bit. It is in the answer when an odd number of pairs have it. That happens when its counts in `arr1` and `arr2` are both odd, so it is in both `first` and `second`. This holds for every bit, so the whole numbers match too.

The rule has a name: AND **distributes** over XOR, as multiplying distributes over adding. In the same way, `(a + b) × (c + d)` gives the sum of all four products.

### The easy slip

It is tempting to walk the two arrays side by side. The picture below runs that code on the same arrays. It looks at three of the nine pairs.

<figure data-figure="by-position"></figure>

The test `trap-diagonal` catches it too: the wrong code returns 1, and the answer is 12.

Another slip is to join the totals with OR. That keeps a bit that only one array has an odd number of. On `[9]` and `[5]` it returns 13, but the only product is 1. The test `one-pair` catches this one.

### Cost

Each array is read once, so the time is O(n + m). For the largest arrays that is 200,000 steps instead of 10 billion. Two totals are kept, so the space is O(1).
