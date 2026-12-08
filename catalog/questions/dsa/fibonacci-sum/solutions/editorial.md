## Walk the range

Build the Fibonacci numbers in order, starting from fib(0) = 0 and fib(1) = 1, and add each one whose position is at least n and at most m. Each step is constant work and the code is short, so it is correct on every small case. But m can be a billion, so this takes O(m) time with O(1) space, which is too slow for the big cases.

## Running total as one Fibonacci number

Add up the first few numbers and look at the totals. fib(0) through fib(3) is 0 + 1 + 1 + 2 = 4, one less than fib(5) = 5. fib(0) through fib(4) is 7, one less than fib(6) = 8. In general, fib(0) through fib(k) adds up to fib(k+2) minus 1.

So the sum from n through m is the total up to m minus the total up to n - 1, which is fib(m+2) minus fib(n+1). Take the result modulo 1000000007, and add the modulus if it came out negative.

Walk through the first example, n = 3 and m = 5. fib(7) = 13 and fib(4) = 3, so the answer is 13 - 3 = 10. That matches 2 + 3 + 5.

Getting fib(m+2) quickly takes fast doubling. Read the bits of the index from the top, keeping the pair (fib(j), fib(j+1)). Doubling uses fib(2j) = fib(j) times (2 fib(j+1) minus fib(j)), and fib(2j+1) = fib(j) squared plus fib(j+1) squared. A set bit then moves the pair up by one more step. For an index near a billion this is about 30 steps. Reduce modulo 1000000007 at every step; a product of two residues fits in a 64-bit integer.

Complexity: O(log m) time and O(1) space per test case, so 1000 test cases are still quick.
