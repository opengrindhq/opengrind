## Count without subtracting

Every operation changes the whole array, so it looks as if we must carry them all out. We don't have to.

### Do the operations first

The simplest way follows the statement. Find the smallest number above 0, take it off every number above 0, and repeat until all are 0.

Each operation reads the whole array. An array of 100 different numbers above 0 needs 100 operations, so that is 100 × 100 steps. If values had no limit, it would be O(n²) time. That is fast enough for 100 numbers, but slow for a long array.

The picture below does this on the first example. Watch the colours: equal numbers share one.

<figure data-figure="operations"></figure>

### One value finished each time

Each operation finished exactly one colour. Equal numbers lose the same amount, so they stay equal and reach 0 together. So this plan uses as many operations as there are **distinct** values above 0, where copies of a value count once.

Could a cleverer `x` finish two colours at once? The next picture tries three amounts on the same array.

<figure data-figure="at-most-one"></figure>

### Count them in one pass

So we never need to subtract anything. Put every number above 0 in a **hash set**, a collection that keeps one copy of each value. Its size is the answer. This saves all the repeated passes: one is enough.

Watch what happens at the 0 and at the second 7.

<figure data-figure="counting"></figure>

The Python solution does this pass in one line. The other three languages write it as a loop, with the set named `distinctPositives`.

### Why it is correct

Two facts together give the answer:

- **No plan can use fewer.** `x` is at most the smallest number above 0, so only that value can reach 0. The others lose the same amount, so different values stay different. One operation finishes one value at most.
- **One plan uses exactly that many.** Taking the smallest number itself always finishes one value.

If every number is 0, the set stays empty and the answer is 0.

### Two wrong turns

Keeping the 0 counts an operation nobody needs. The picture shows it on `[0, 5]`, the test `trap-counting-zeros`.

<figure data-figure="zero-counted"></figure>

Taking off 1 each time is allowed, but wasteful. It needs as many operations as the largest number. On `[6, 6, 6, 6]`, the test `all-equal-positive`, that is 6 operations. Taking off 6 needs only one.

### Cost

We read each number once, and adding it to the set takes constant time on average. That is O(n) time.

The set can hold every number when all are different, so it takes O(n) space. Here values stop at 100, so it never holds more than 100 of them.
