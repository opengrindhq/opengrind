from functools import lru_cache


def count_prime_digit_multiples(a: int, b: int, k: int) -> int:
    primes = {2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}

    @lru_cache(maxsize=None)
    def ways(left, rem, s):
        # Digit strings of length left that finish divisible by k with a prime digit sum.
        if left == 0:
            return 1 if rem == 0 and s in primes else 0
        return sum(ways(left - 1, (rem * 10 + d) % k, s + d) for d in range(10))

    def upto(x):
        # Count N from 0 to x. Zero never counts, since its digit sum is 0.
        digits = [int(c) for c in str(x)]
        n = len(digits)
        total = 0
        rem = s = 0
        for i, c in enumerate(digits):
            for d in range(c):
                total += ways(n - i - 1, (rem * 10 + d) % k, s + d)
            rem = (rem * 10 + c) % k
            s += c
        if rem == 0 and s in primes:
            total += 1
        return total

    return upto(b) - upto(a - 1)
