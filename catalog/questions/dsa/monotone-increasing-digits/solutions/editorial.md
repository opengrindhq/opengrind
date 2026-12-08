## Count down from n

Start at `n` and check whether its digits ever drop, that is, whether some digit is bigger than the one to its right. If none do, `n` is the answer. If one does, subtract 1 and check again. The first number that passes is the answer, since every bigger number up to `n` has already failed.

This is correct, but the answer can be far below `n`. For `n = 211,111,111` the answer is `199,999,999`, which is about 11 million steps, and a value near a billion can take hundreds of millions. O(n) time in the worst case, O(1) space.

## Repair the digits once

Read the digits from the left. Find the first place where a digit is bigger than the one after it. Call that place `i`, so the digit at `i - 1` is bigger than the digit at `i`.

Lowering the digit at `i - 1` by one makes it no bigger than the one after it. But it may now be bigger than the digit before it, so step back and lower that one too, as long as there is a drop. Once the drops are gone, every digit after the last changed one becomes 9. That's the biggest choice that still keeps the order, and it can't exceed `n`, since the first changed digit is smaller than before.

Take `n = 120`. The first drop is between the 2 and the 0, so lower the 2 to 1. Then the 1 at the front is no bigger than the 1 after it, so nothing else changes. Fill the digits after the changed one with 9s: `1`, `1`, `9`. The answer is 119.

O(log n) time, since there are about ten digits, and O(log n) space to hold them.
