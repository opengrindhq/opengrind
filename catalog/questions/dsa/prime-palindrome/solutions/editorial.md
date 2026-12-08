## Test every number

Start at `n` and check each number in turn. A number is an answer when it is prime and reads the same both ways. A prime test that divides by every number below it takes about as long as the number itself. That is correct, but near the top of the range it is far too slow: O(A²) time for an answer `A`, O(1) space.

## Build palindromes from their first half

Two facts shrink the search.

First, a palindrome with an even number of digits is always a multiple of 11. Its digits pair up around the middle, so its alternating digit sum is zero. That leaves 11 as the only prime palindrome with an even number of digits.

Second, a palindrome is fixed by its first half. For five digits, the first three digits `100` give `10001`, `101` gives `10101`, and so on. For a fixed digit count, these come out in increasing order.

So for each odd digit count, build palindromes from their first half, skip any below `n`, and test each one for primality by dividing by odd numbers up to its square root. Stop at the first prime.

Take `n = 1000`. The four-digit palindromes are all multiples of 11, so the search moves to five digits. The first halves `100`, `101`, `102` and `103` build `10001` (73 × 137), `10101` (3 × 7 × 13 × 37), `10201` (101 × 101) and `10301`. The first three are composite, and `10301` is prime, so the answer is `10301`.

The search visits only the palindromes it builds before the first prime, so the work is O(K × √A) time for K palindromes visited, and O(1) space.
