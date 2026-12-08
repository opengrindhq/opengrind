## Rescan at every day

For each day, count the absences in the record so far, and check whether the last three days are all late. Stop with no as soon as either check fails. Each day costs a fresh count of up to 1000 letters, so this is O(n²) time and O(1) space. Adding up the prefixes at the limit comes to about half a million letter reads, which is quick enough, so it is a fine first answer.

## One pass with two counters

Keep two numbers: `absences`, and `late_run`, the number of late days in a row so far.

- An `A` adds one to `absences`.
- An `L` adds one to `late_run`. Three in a row means no, so stop there.
- A `P` or an `A` ends any late run, so reset `late_run` to zero.

At the end, the answer is yes when `absences` is less than two. The record is read once, and only two counters are kept: O(n) time, O(1) space.

On the third example, `LLLPA`, the run reaches three on the third day. The answer is no at that point, and the rest of the record is never read.
