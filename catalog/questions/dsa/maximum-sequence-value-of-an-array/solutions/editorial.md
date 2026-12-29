## OR values reachable from each side

A pick has two halves, and we want their ORs to differ as much as possible. A choice that looks good for one half may be bad against the other. So we can't settle either half on its own.

The simplest way is to try every pick of `2k` elements. With 400 numbers and `k = 3`, that is more than 5 trillion picks. It grows much faster still as `k` grows.

### Two ideas that shrink the work

**Cut the array.** The first half always ends before the second half starts. So every pick has a cut somewhere between its halves. For one cut, the left side chooses `k` numbers and the right side chooses `k` numbers, and neither choice limits the other.

**Remember ORs, not picks.** Every number is below 128, so it has 7 bits. An OR of such numbers also has 7 bits. However many ways there are to choose `k` numbers, they make at most 128 different ORs. The final XOR only looks at the ORs, so two choices with the same OR are worth the same.

### Which ORs can one side make?

Keep one row for each count of numbers taken, from 0 to `k`. A row marks every OR that some choice of that many numbers makes. When a new number `x` arrives, we may skip it, so all marks stay. Or we take it: an OR `v` in one row puts a mark at `v | x` in the row below.

The picture below runs this for `[4, 2, 3, 1, 5]` with `k = 2`. Watch the last row when the 1 is read: three pairs arrive, but only one OR is new.

<figure data-figure="reach"></figure>

After each number we save a copy of the last row. Reading from the left gives the ORs for the left side of every cut. Reading from the right gives the same for every right side. Filling rows from the rows above like this is dynamic programming.

### Try every cut

Now each cut has two saved rows. Take every OR on the left and pair it with every OR on the right. The picture below does this for the same numbers.

<figure data-figure="cuts"></figure>

### Why it's correct

Every pick has a cut between its halves, and we try every cut. At that cut, the two saved rows hold the ORs of both halves. So its value is among the pairs we try. In the other direction, any pair we try comes from a real choice on each side, so we never count a value that no pick has.

### Why the largest OR is not enough

It is tempting to save only the largest OR for each side. The picture below runs that idea on the test `xor-not-or`.

<figure data-figure="largest-only"></figure>

It returns 2, but the answer is 3. The 2 it threw away was the better partner for the 1.

### Details in the code

Update the rows from `k` down to 1. Going up, row 1 would take `x` first, and row 2 would then take the same `x` again. On `five-numbers` that returns 7 instead of 6.

For the cut after position `p`, the right side has `n - p - 1` numbers. Its saved row is therefore at index `n - p - 2` of the pass from the right.

The Python code packs a row into one integer: bit `v` is 1 when OR `v` can be made. Then `or_image` moves a whole row in a few steps, and `xor_image` finds every XOR with one left OR at once. The other languages use a list of true and false values.

### Cost

Each pass updates `k` rows of 128 cells for each of the `n` numbers. Then each of the `n - 1` cuts tries at most 128 × 128 pairs. That is O(n · (k + 128) · 128) time, about 27 million steps at the limits. The saved rows take O(n · 128) space.
