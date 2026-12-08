## Try every set of powers

The only powers that can matter are those no larger than `n`. For `n` up to ten million there are at most 15 of them: 1, 3, 9, and so on up to 3 to the power 14. Each power is either in the sum or left out, so there are about 32,000 sets to try. For each set, check whether its sum equals `n`. That is correct. Its time grows with the number of powers, which is about log base 3 of `n`, so it grows exponentially in that count: O(2^L · L) time, with L about log base 3 of `n`, and O(L) space.

## Read n in base three

Every whole number has one representation in base three, where each digit is 0, 1 or 2. Digit `d` counts how many times the power 3 to the power `d` is used. A digit of 2 would need that power twice, which is not allowed. So `n` works exactly when no digit is 2.

Check this with a loop. While `n` is above zero, take `n` mod 3. If it is 2, return false. Otherwise divide `n` by 3 and repeat. If the loop ends without finding a 2, return true. This takes O(log n) time and O(1) space.

Walk through `36`. Dividing by 3 gives the remainders 0, 0, 1, 1, so 36 reads as 1100 in base three. That is 27 + 9. No digit is 2, so the answer is true.
