## Check every base

Go through the bases from 2 to `n - 2`. In each base, write `n` out, one digit at a time from the end, and check whether the digits read the same both ways. The moment one base fails, the answer is false. If every base passes, it's true.

This is correct. For each base it takes O(log n) digit steps, and there are at most `n` bases, so the worst case is O(n log n) time with O(log n) space. At the limit of 100,000, that's fast, and no test is too slow for it. Most inputs stop at base 2 or 3 anyway.

## Know the answer is always false

Take the largest base in range, `b = n - 2`. For `n >= 5`, that base is at least 3, so the digit 2 exists in it. Then `n = 1 × b + 2`, which is written as the two digits `1` and `2`. Those don't read the same both ways, so base `b` always fails.

For `n = 4`, the only base is 2, and 4 is `100` in base 2, which fails too.

So no integer from 4 up is strictly palindromic. The answer is always false, and the function can return it straight away: O(1) time, O(1) space.

Check the first example, `n = 5`. Base 3 is the largest base, and 5 is `12` there. Base 2 is a palindrome (`101`), but one failing base is enough.
