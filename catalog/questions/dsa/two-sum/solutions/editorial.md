## Check every pair

Any two different positions make a candidate pair. Try each one: add the two values and compare with the target. The first pair that matches is the answer. It is correct, because every pair gets checked.

With 10,000 numbers there are about 50 million pairs, so this is O(n²) time and O(1) space. On the largest inputs that is about 50 million checks, and the time grows with the square of the list, so the one-pass method below is the better choice.

## One pass with a lookup table

For each value, the partner that finishes the pair is fixed: the target minus the value. So walk the list once and keep a table from each value to its position. At each step, look up the partner. If it is in the table, the earlier position and this one are the answer. If not, record this value and move on.

The picture below walks the first example, one number at a time.

<figure data-figure="lookup"></figure>

Check the partner before recording the current value. Otherwise a value could pair with itself when the target is double it.

On the first example, `nums = [5, -2, 8, 1]` with target 9:

| Position | Value | Partner needed | Found earlier? | Table after the step |
|---|---|---|---|---|
| 0 | 5 | 4 | no | {5: 0} |
| 1 | -2 | 11 | no | {5: 0, -2: 1} |
| 2 | 8 | 1 | no | {5: 0, -2: 1, 8: 2} |
| 3 | 1 | 8 | yes, at 2 | returns [2, 3] |

Each value is looked up and stored once: O(n) time, and O(n) space for the table.
