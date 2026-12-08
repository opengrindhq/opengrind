## Count the digits, then place the pairs

Only the number of copies of each digit matters, not where it sits in the string. Count the digits first, with ten counters.

A digit with two or more copies can sit on both sides of the centre. So each digit `d` from 9 down to 1 gives `count[d] / 2` copies to the left half, and the half is written with the largest digits first. This keeps the answer as large as possible, since the leftmost digits decide the size.

Zeros are the one exception. A zero can't start the number. So zeros join the half only after a nonzero digit has put something in it.

The middle is the largest digit with an odd count, if there is one. Only one digit can stand alone, so the largest one wins. The right half is the left half reversed.

If the left half is empty, the answer is just the middle digit, or `0` when no digit can stand alone.

On the first example, `num = "2300772"`: the counts are 0 twice, 2 twice, 3 once and 7 twice. The left half is `7`, `2`, then one `0`, giving `720`. The 3 has an odd count and is the largest such digit, so it is the middle. The answer is `720` + `3` + `027`, which is `7203027`.

Counting takes O(n) time, with a fixed number of ten counters and the output of length at most n: O(n) time and O(n) space for the answer.
