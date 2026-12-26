## Visit every pair

The question talks about pairs, and there can be a huge number of them. The plain way visits them all. Two loops take each number of `nums1` with each number of `nums2`, and XOR every pair into one running `result`.

The picture below does this for five numbers and four numbers. Each step visits one row. Watch the last column.

<figure data-figure="every-pair"></figure>

This is correct, but the work is the product of the two lengths. With 100,000 numbers in each array, that is 10 billion pairs, far too slow. It needs only `result`, so the space is O(1).

The last column gives a hint, though. It goes back and forth between 0 and 5, so every row changes `result` in the same way. The row's own number seems to make no difference.

## Skip the pairs

XOR can be done in any order. So `(a ^ b) ^ (a ^ c)` is just `a`, `b`, `a` and `c`, all XORed together. We can stop thinking of pairs and count how many copies of each number go in.

XORing a number in flips some bits of `result`. A second copy flips the same bits back, so two copies **cancel**. The picture below shows the second example, where 9 is in all three pairs.

<figure data-figure="three-copies"></figure>

An even number of copies cancels completely. An odd number leaves exactly one. So how many copies does each number have? A number of `nums1` meets every number of `nums2` once, so it has `len(nums2)` copies. A number of `nums2` has `len(nums1)` copies.

That gives two checks. If `len(nums2)` is odd, XOR every number of `nums1` into `result`, once each. If `len(nums1)` is odd, do the same with `nums2`. No pair is ever visited.

Here are the twenty pairs from the first picture again, with their copies crossed out.

<figure data-figure="skip-pairs"></figure>

That explains the last column earlier. In each row, the row's own number has four copies, so it cancels. Every row leaves the same `2 ^ 14 ^ 1 ^ 8`, which is 5. So `result` flips between 0 and 5.

### Why it is correct

Every pair adds one copy of each of its two numbers, and nothing else goes into `result`. So counting copies counts everything. The code then does what the copies would have done: it leaves a number out when they all cancel, and XORs it in once when one stays.

Equal values need no special care, since each position has its own copies. If both lengths are even, everything cancels and the answer is 0. If both are odd, both arrays go in, as in the second example.

### The easy slip

It is tempting to judge each array by its own length. The picture below runs that code on the same two arrays. It keeps the numbers that cancel and drops the ones that stay.

<figure data-figure="own-length"></figure>

The short test `parity-trap` catches it too. For `[1, 2]` and `[4]` the pairs give 5 and 6, so the answer is 3. The wrong code returns 4.

Another slip is to XOR all the numbers in once, with no check at all. On `[1, 1]` and `[2]` it returns 2. But 2 is in two pairs, so it cancels, and the answer is 0. The test `all-elements-trap` catches this one.

### Cost

Each array is read at most once, so the time is O(n + m) instead of O(n × m). For the largest arrays that is 200,000 steps instead of 10 billion. Only `result` is kept, so the space is still O(1).
