## Check every number

Test each integer from 1 to N: turn it into text, compare it with its reverse, and keep the matches. This is correct, and the list comes out sorted for free. But N can be a billion, so this means a billion checks: `O(N log N)` time and `O(P)` space for the output, where P is the number of palindromes. The answer itself has only about 110,000 values, so most of that work is wasted.

## Mirror the first half

A palindrome is decided by its first half. Take a digit length, say 3. Its first half is the first two digits, and the last digit copies the first. Each digit length from 1 up to the digits of N gets its own group, and the groups are visited shortest first.

Within one length, a bigger first half gives a bigger palindrome. So walk the first halves in increasing order, build each palindrome by mirroring the first half (the middle digit of an odd length is not repeated), and stop the length when a value passes N. Every value appended is already in order, so no sort is needed.

Walkthrough with N = 121. Length 1 gives 1 to 9. Length 2 gives 11, 22, and so on up to 99. Length 3 starts with first halves 10, 11 and 12, which mirror to 101, 111 and 121. The first half 13 gives 131, above 121, so that length stops. The answer has 21 values.

Cost: the work is one step per palindrome found, plus one stop per length. With P palindromes in the answer, that is `O(P log N)` time and `O(P)` space for the output. Far fewer steps than a billion checks.
