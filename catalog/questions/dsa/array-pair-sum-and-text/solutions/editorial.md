## Keep the array, and only read it

Each method is a few lines, and each has one easy slip. A careless `add` changes the array it should only read. A careless `to_string` writes a comma that should not be there.

### The sum

Take the most direct way: put the other values into the stored array, then total it. The picture below runs that on six calls. Watch the red values.

<figure data-figure="extended"></figure>

The first sum is right. But the instance now holds values it was not built with, and every later answer counts them. It is slower too: each total reads every value added so far.

So don't write to the array at all. The sum of both arrays is the total of one plus the total of the other. Two totals can be worked out by reading alone. The picture below runs the same six calls. Watch `nums` stay the same.

<figure data-figure="fresh"></figure>

### The text

The first way to try is a loop that writes each value and then a comma. That leaves one comma too many, so the loop is followed by a cut. The picture below does this for arrays of four sizes.

<figure data-figure="comma-after"></figure>

The cut trusts that the last character is a comma. With no values there is no comma, and the opening bracket goes instead. `empty-plus-empty` catches it.

A comma belongs to a gap, the place between two neighbouring values. Write commas only there, and nothing has to be cut. The picture below shows the same four arrays.

<figure data-figure="between"></figure>

Most languages have a call that does exactly this, named `join`. Python and JavaScript use it here. The C++ and Java loops do the same by hand: they write a comma before every value but the first.

This saves no time over the cut. It removes the special case.

### Why it's correct

Every value of both arrays is in exactly one of the two totals, so the sum misses nothing. An empty array totals zero. When `other` holds the same values as `nums`, each value is counted once in each total, which is twice, as asked.

An array of `n` values has `n - 1` gaps, and an empty one has none. So one comma per gap is right at every size.

Neither method writes to `nums`, so the order and number of calls can't change an answer.

One more slip is a space after each comma, which is how many languages print a list. The text must match exactly, so `negatives-print` fails on it.

### Cost

`add` reads each value once: O(n + m) time for arrays of `n` and `m` values, and O(1) extra space. `to_string` takes O(n) time, and O(n) space for the text it returns.

The largest sum is 2,000 values of a million each, which is two billion. That still fits in a signed 32-bit integer.
