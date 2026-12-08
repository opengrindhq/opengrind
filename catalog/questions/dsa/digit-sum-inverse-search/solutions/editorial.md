## Check every number below n

The simplest method tries every `x` from 1 up to `n - 1`, adds the digit sum of `x`, and keeps the values that equal `n`. If none are kept, the answer is -1. This is correct for every input, since it checks every candidate. But `n` can be near a trillion, so the loop has a trillion steps. Time is O(n log n).

## Check only the window just below n

Any answer `x` satisfies `n - x` equal to its digit sum. A digit sum is at most 9 for each digit, and `x` has no more digits than `n`. So `n - x` is at most `9 * digits(n)`. For `n` up to a trillion, that is at most 117, so the only candidates are the numbers from `n - 9 * digits(n)` up to `n - 1`.

Take `n = 103`, which has 3 digits. The window is 76 to 102. Checking those: 92 has digit sum 11, and 92 + 11 = 103. The number 101 has digit sum 2, and 101 + 2 = 103. Both are kept, and no others in the window work, so the answer is `[92, 101]`.

Each candidate costs about 13 digit steps, and there are at most 117 candidates, so the time is O((log n)^2). The space is only the list of answers.
