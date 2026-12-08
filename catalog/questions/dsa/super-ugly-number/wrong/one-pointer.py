def nth_super_ugly_number(n: int, primes: list[int]) -> int:
    # Wrong on purpose: when two primes reach the same value, only the first of them moves on.
    ugly = [1]
    pointer = [0] * len(primes)
    while len(ugly) < n:
        candidates = [ugly[pointer[j]] * primes[j] for j in range(len(primes))]
        value = min(candidates)
        ugly.append(value)
        pointer[candidates.index(value)] += 1
    return ugly[n - 1]
