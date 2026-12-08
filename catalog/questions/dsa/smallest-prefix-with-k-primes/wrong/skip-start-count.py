from bisect import bisect_left
from itertools import accumulate


def smallest_prefix_with_k_primes(queries: list[list[int]]) -> list[int]:
    # Wrong on purpose: the base count is taken up to A, so a prime at A is counted in the base.
    limit = max(b for _, b, _ in queries)
    is_prime = bytearray([1]) * (limit + 1)
    is_prime[0] = 0
    is_prime[1] = 0
    for i in range(2, int(limit ** 0.5) + 1):
        if is_prime[i]:
            is_prime[i * i::i] = bytearray(len(range(i * i, limit + 1, i)))
    count = list(accumulate(is_prime))
    answers = []
    for a, b, k in queries:
        target = count[a] + k
        if target > count[b]:
            answers.append(-1)
        else:
            answers.append(bisect_left(count, target))
    return answers
