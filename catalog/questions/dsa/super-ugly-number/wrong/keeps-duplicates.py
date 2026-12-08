import heapq


def nth_super_ugly_number(n: int, primes: list[int]) -> int:
    # Wrong on purpose: a value produced by two primes is appended twice.
    ugly = [1]
    pointer = [0] * len(primes)
    heap = [(p, j) for j, p in enumerate(primes)]
    heapq.heapify(heap)
    while len(ugly) < n:
        value, j = heapq.heappop(heap)
        ugly.append(value)
        pointer[j] += 1
        heapq.heappush(heap, (ugly[pointer[j]] * primes[j], j))
    return ugly[n - 1]
