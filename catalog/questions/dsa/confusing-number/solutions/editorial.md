## Turn the digits one at a time

Only some digits can be turned: 0, 1, 6, 8 and 9. Each turns into a fixed digit: 0 into 0, 1 into 1, 6 into 9, 8 into 8, and 9 into 6. Any other digit means the number can't be turned, so the answer is `false`.

Turning a number reverses its digits. So walk the digits from the last one to the first. Each digit turned becomes the next digit of the new number, built from the left. Once every digit is done, compare the new number with n. If they differ, the number is confusing.

A zero at the end of n ends up at the front of the turned number. Its value drops out on its own, which is exactly the leading-zero rule in the statement.

Take `n = 89`. The last digit 9 turns into 6, so the new number starts as 6. The digit 8 turns into 8, so the new number becomes 68. The turned number is 68, which is not 89, so the answer is `true`.

There are at most ten digits, so this is O(log n) time and O(1) space. It is effectively constant for this range.
