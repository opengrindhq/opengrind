## Test every integer in turn

A k-mirror number must read the same both ways in two bases at once. There is no formula for the next one, so we have to search.

The simplest search goes up from 1 and tests every integer in both bases. To get the base `k` digits, divide by `k` again and again and collect the remainders. They come out last digit first. Keep each number that passes, and stop after `n` of them.

The picture below does this for the first example, `k = 4` and `n = 5`. Watch the last step.

<figure data-figure="scan"></figure>

This is correct, because no integer is skipped and the smallest ones come first. But it spends 49 failed tests between 5 and 55. The gaps grow quickly. For `k = 7` and `n = 30`, the last number kept is above 64 billion.

If M is the last number kept, the time is O(M × log M), since each test reads the number's digits. The space is O(log M), for the digits of one number.

## Build base 10 palindromes and test them

Look at the crosses in that picture. Those 41 numbers fail in base 10 already, so their base 4 digits never mattered. We only want to test the numbers without a cross.

We don't have to search for them. A base 10 palindrome is fixed by its first half, so we can build each one directly. The picture below builds two from the half 12, then shows the order to build them in.

<figure data-figure="half"></figure>

So go through the lengths 1, 2, 3 and on. For each length, go through every half from the smallest. Build the palindrome, then test it in base `k`. Stop at the `n`th one that passes.

The picture below runs this on the first example. The two rows of digits are the test: they must match in every place.

<figure data-figure="walk"></figure>

It took 14 tests, not 55. The orange numbers are the same ones as before. Only the crossed-out numbers are gone.

### Why it's correct

Every k-mirror number is a base 10 palindrome, and every palindrome has exactly one first half. So each candidate is built once, and none is missed. They come out from smallest to largest, so the first `n` that pass are the `n` smallest.

That order is easy to lose. Suppose you build the odd and the even palindrome from each half together. Then 1221 comes before 252, because half 12 comes before half 25. For `k = 5` and `n = 7`, that returns 1325, but the answer is 356.

The total can pass the 32-bit limit, so C++ and Java need a 64-bit integer.

### Cost

A palindrome with L digits has a half of about L / 2 digits. So there are about √M palindromes up to M, where M is the last number kept. Each takes O(log M) time to build and test, which makes O(√M × log M) in all. The constraints never need more than 744,544 palindromes. The space is O(log M), for the digits of one number.
