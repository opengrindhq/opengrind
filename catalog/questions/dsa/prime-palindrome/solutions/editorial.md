## Test every number

Primes thin out as numbers grow, and so do palindromes. A number that is both can be a long way above `n`.

The simplest way is to start at `n` and walk up. Test whether each number is prime, by dividing by every smaller number from 2. If it is, check that it reads the same both ways. Return the first number that passes both.

This is correct, because no number is skipped. But a prime takes about as many divisions as its own size. Near 100,000,000 that is about 100 million divisions for one prime, and the walk meets many. For an answer A, the time is at most O(A²), with O(1) space if we don't count the text of one number.

## Build the palindromes and test only those

Most of those tests are wasted. Only a palindrome can be the answer, so we should only test palindromes. Two facts tell us which ones to build.

### Skip an even number of digits

Try 1221, 3443 and 123321. Each one is a multiple of 11. The picture below shows why that is no accident. Watch what each pair of equal digits is worth.

<figure data-figure="elevens"></figure>

So 11 is the only prime palindrome with an even number of digits. The code checks 2, 3, 5, 7 and 11 first. After them it uses only odd numbers of digits.

### Build the rest in order

Take the digits up to and including the middle one, and call them the half. They fix the whole palindrome: copy them in reverse, without the middle digit. When the half goes up by one, the palindrome goes up too. So counting through the halves gives every palindrome of that length, in order.

The picture below does this for `n = 1000`. Watch the half count up from 100.

<figure data-figure="build"></figure>

The loop starts at the smallest half of its length, so it can build palindromes below `n`. Skip those without a prime test. For `n = 12300`, the halves 100 to 122 are skipped, and 123 gives 12321, the first one to test.

If no palindrome of this length passes, add two digits and go on.

### Why it's correct

Every prime palindrome above 11 has an odd number of digits, so it has a half that we count through. The palindromes come in increasing order. The first prime one that is at least `n` is therefore the smallest.

The trap is to skip every even number of digits. For `n = 10`, that code never sees 11 and returns 101.

### Cost

The picture below counts the prime tests for `n = 1000`, with both ways of searching.

<figure data-figure="fewer"></figure>

The gap can be far wider. For `n = 10,000,000`, the walk tests 90,030,002 numbers, and this way tests 4.

Each prime test divides by odd numbers up to the square root, so it takes at most about √A steps. With K palindromes built, the time is O(K × √A). K is about 9,000 at most within these limits, and most of those are only skipped for being below `n`. The space is O(1), because we keep one palindrome at a time.
