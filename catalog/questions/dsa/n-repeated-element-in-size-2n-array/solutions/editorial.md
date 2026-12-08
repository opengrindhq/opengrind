## Count each value

Take each value in turn and count how many times it appears in the array. The first value that appears more than once is the answer.

Each count scans the whole array, so the work is O(n²) time for an array of length 2n, and O(1) extra space. At the largest size, that is about 10^8 comparisons. It still finishes every test within the limit, so it is a correct answer and a good starting point. The faster approach below is the one to give.

## Remember what has been seen

Walk the array once and keep a set of the values you have passed. Each value that is not yet in the set goes in. The first value that is already in the set is the answer.

This works because every value except the answer appears once. The only value that can come up a second time is the repeated one, and the first time that happens, you have found it.

Take `[0, 3, 8, 3, 1, 3]`:

| Value | Already seen? | Set after this step |
|---|---|---|
| 0 | no | {0} |
| 3 | no | {0, 3} |
| 8 | no | {0, 3, 8} |
| 3 | yes, so return 3 | |

The answer is 3. The walk reads each value once, so O(n) time, and the set can hold about n values, so O(n) space.
