## Check each number

The range holds at most 10,000 numbers, and none has more than five digits. So the direct method is fast enough: test every number on its own.

For a number `n`, take its digits from the last one to the first, using a remainder and a division by ten. If a digit is zero, reject `n`. If `n` leaves a remainder when divided by that digit, reject `n` too. A number that passes every digit is kept.

Walk through `left = 10`, `right = 20`:

- 10 has a zero digit: rejected.
- 11: both digits are 1, and 1 divides 11: kept.
- 12: 2 divides 12 and so does 1: kept.
- 13: 3 leaves a remainder of 1: rejected.
- 14: 4 leaves a remainder of 2: rejected.
- 15: 5 divides 15 and so does 1: kept.
- 16 to 19: rejected, since 6, 7, 8 and 9 each leave a remainder.
- 20: has a zero digit: rejected.

The answer is 11, 12 and 15.

Time: O(R × d), where R is the number of values in the range and d is the digit count, at most 5. Space: O(1) beyond the answer list.
