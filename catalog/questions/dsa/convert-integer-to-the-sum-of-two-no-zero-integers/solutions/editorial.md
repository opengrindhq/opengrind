## Try each split

Any pair `a` and `b` with `a + b = n` is a split. The only thing to avoid is a zero digit in either part. Many splits are valid, so the task is to find one.

Start with `a = 1` and `b = n - 1`. Check both parts for a zero digit. If either part has one, move `a` up by one and try again, until both parts are zero-free. Then return them.

The check for a zero digit reads the digits of a number. It costs time in proportion to how many digits there are, which is at most five here.

Take the example `n = 1000`. With `a = 1`, the part `b` is 999. Neither 1 nor 999 has a zero, so the first split works, and the search stops at once. The answer is `[1, 999]`.

Now take `n = 101`. The split `1` and `100` fails, because 100 has zeros. The search moves on to `2` and `99`, which both pass.

Each try costs O(log n) for the digit check, and there are at most n - 1 tries. That makes the time O(n log n) and the space O(1). With n at most 10,000, that is fast.

Fixing one split in advance does not work. Neither `1` and `n - 1`, nor two halves, is safe for every n.
