## Try every divisor

A number `n` is prime when no whole number from 2 up to `n - 1` divides it evenly. Test each candidate and return false at the first hit. That is up to `n - 2` checks, so O(n) time and O(1) space. With `n` at most 10000, this is already fast enough, so it is a correct answer to give first.

## Stop at the square root

Divisors come in pairs: if `d` divides `n`, so does `n / d`. One member of every pair is at most the square root of `n`. So it is enough to try `i` while `i * i <= n`. If none of them divides `n`, the number is prime. This takes O(sqrt(n)) time and O(1) space.

Walk through `n = 91`. Try `i = 2`: remainder 1. Try `i = 3`: remainder 1. Try `i = 4`: remainder 3. Try `i = 5`: remainder 1. Try `i = 6`: remainder 1. Try `i = 7`: 91 is 7 times 13, so the remainder is 0 and the answer is false. The loop stops at the first divisor it finds, 7, and never needs the larger partner 13.
