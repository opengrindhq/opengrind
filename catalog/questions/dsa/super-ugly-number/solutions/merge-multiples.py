import heapq


def nth_super_ugly_number(n: int, primes: list[int]) -> int:
    ugly = [1]
    pointer = [0] * len(primes)  # for each prime, the earliest number it has not multiplied yet
    heap = [(p, j) for j, p in enumerate(primes)]
    heapq.heapify(heap)
    while len(ugly) < n:
        value = heap[0][0]
        ugly.append(value)
        # Several primes can reach the same value; each of them moves on, so the value is listed once.
        while heap and heap[0][0] == value:
            _, j = heapq.heappop(heap)
            pointer[j] += 1
            product = ugly[pointer[j]] * primes[j]
            heapq.heappush(heap, (product, j))
    return ugly[n - 1]
