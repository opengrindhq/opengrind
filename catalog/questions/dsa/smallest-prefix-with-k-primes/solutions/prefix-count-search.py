from itertools import accumulate
from math import isqrt


def smallest_prefix_with_k_primes(queries: list[list[int]]) -> list[int]:
    limit = max(b for _, b, _ in queries)
    is_prime = [True] * (limit + 1)
    is_prime[0] = is_prime[1] = False
    for i in range(2, isqrt(limit) + 1):
        if is_prime[i]:
            square = i * i  # smaller multiples of i are already struck out
            is_prime[square::i] = [False] * len(range(square, limit + 1, i))
    count = list(accumulate(map(int, is_prime)))  # count[x] = primes from 1 to x
    answers = []
    for a, b, k in queries:
        before = count[a - 1]  # primes too small for this query
        target = before + k
        reach = count[b]
        if reach < target:
            answers.append(-1)
            continue
        lo, hi = 0, len(count)
        while lo < hi:  # find the first x with count[x] >= target
            mid = (lo + hi) // 2
            mid_count = count[mid]
            if mid_count < target:
                lo = mid + 1
            else:
                hi = mid
        answers.append(lo)
    return answers
