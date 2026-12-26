## Follow the largest value down

The rule about which `h` is allowed looks like a puzzle at every operation. It leaves far less choice than it seems.

The direct way is to carry the operations out. Find the largest value and the next value down, lower the one to the other, and repeat until every entry is `k`. With 100 entries there can be up to 99 operations, and each one reads the whole array. That is about 10,000 entries read, which is fast enough here. But we only want the number of operations, so all that lowering is wasted work.

### What one operation can do

Every entry above `h` must hold the same value. So those entries all hold the largest value in the array, and no other entry can change.

The picture below tries three values of `h` on the first example. Watch the last column of the table, the values still above `k`.

<figure data-figure="pick-h"></figure>

One operation removes at most one value above `k`. The best `h` is the next value down, or `k` itself when nothing lies between. That choice is always allowed, because only the largest value is above it.

The next picture makes that choice each time. Below the array, each different value is written once.

<figure data-figure="one-at-a-time"></figure>

So the answer is the number of different values above `k`. We can count them without lowering anything:

1. If any entry is less than `k`, return `-1`.
2. Put every entry greater than `k` in a set, which holds each value once.
3. Return the size of the set.

### Why it is correct

Each operation removes at most one different value above `k`, and at the end none may be left. So we need at least one operation for each. Going to the next value down removes exactly one each time, so that many is also enough.

An entry below `k` is another matter, because operations never raise anything. The picture below runs the code's check on the test `has-smaller-element`.

<figure data-figure="below-k"></figure>

Three more slips are easy to make:

- **Counting `k` itself.** Entries equal to `k` need no operation. In the test `already-all-k` every entry is 5 and so is `k`, and the answer is 0, not 1.
- **Counting entries, not values.** Equal entries come down together. The test `multiple-duplicates-valid` has four entries above `k` but only two different values, so the answer is 2.
- **Expecting `k` to be in the array.** In `all-elements-greater-no-k`, the values 7, 9 and 11 must reach 4. The last operation uses `h = 4`, though no entry holds 4 yet. The answer is 3.

### Cost

Let `n` be the length of the array. Each entry is read at most twice, and adding to a set takes constant time on average, so the time is O(n). The set can hold every entry, so the extra space is O(n).

Carrying the operations out takes O(n · d), where `d` is the number of different values above `k`. For 100 entries, counting replaces about 10,000 reads with at most 200.

The Python version checks every entry first and then builds the set. The other three do both in one read. The answer is the same, because one entry below `k` settles it whatever the set holds.
