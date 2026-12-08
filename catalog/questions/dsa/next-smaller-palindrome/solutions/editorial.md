## Work on the left half

A palindrome is set by its left half: the first `(n + 1) / 2` digits fix the rest. To get a palindrome smaller than `s`, the left half has to get smaller too. The best choice is the left half minus one, copied back in reverse onto the right side.

Subtracting one from the left half works like school subtraction. Trailing zeros turn into nines, and the last digit that isn't zero drops by one. Copy the result to the right, leaving out the middle digit when the length is odd.

One case breaks this. If the left half is `1` followed by zeros, subtracting one gives a leading zero, and no palindrome of the same length fits. The answer then has one digit fewer, and the largest palindrome of that length is all nines. For the input `1` the answer is `0`.

## Walk through 12321

The left half is `123`. Subtract one to get `122`. Copy it back: `122` then `21`, giving `12221`. Nothing between `12221` and `12321` is a palindrome, so that is the answer.

Another check: for `1221`, the left half `12` becomes `11`, and the answer is `1111`.

## Complexity

The code makes a few passes over the digits, so the time is O(n). It builds one new string of the same length, so the space is O(n). Counting down one number at a time is correct but hopeless: between two palindromes there can be far more numbers than anyone could visit.
