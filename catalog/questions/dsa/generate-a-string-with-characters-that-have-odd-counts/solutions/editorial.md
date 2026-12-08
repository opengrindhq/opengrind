## One long run, plus one extra letter when n is even

Any string is accepted as long as its letters each appear an odd number of times. So the task is to find a shape that always works.

When `n` is odd, a single letter repeated `n` times works. Its count is `n`, which is odd.

When `n` is even, a single letter repeated `n` times fails, because its count is even. Instead, repeat one letter `n - 1` times. That count is odd, since `n - 1` is odd. Then add one different letter, once. Its count is 1, which is odd too. The string is exactly `n` characters long.

Take `n = 6`. Five copies of `a` and one `b` gives `aaaaab`. The count of `a` is 5 and the count of `b` is 1, so both are odd.

Building the string takes O(n) time, and the output itself takes O(n) space.
