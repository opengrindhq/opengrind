import heapq


def min_operations(n: int, m: int) -> int:
    digits = len(str(n))
    size = 10 ** digits
    prime = [True] * size
    prime[0] = prime[1] = False
    for p in range(2, int(size ** 0.5) + 1):
        if prime[p]:
            prime[p * p::p] = [False] * len(range(p * p, size, p))  # every multiple of p from p * p on
    if prime[n] or prime[m]:
        return -1
    # best[value]: the cheapest total cost found so far for reaching value, counting every value on the route.
    best = {n: n}
    heap = [(n, n)]
    while heap:
        cost, value = heapq.heappop(heap)
        if value == m:
            return cost
        if cost > best[value]:
            continue
        for place in range(digits):
            unit = 10 ** place
            digit = value // unit % 10
            for step in (1, -1):
                if 0 <= digit + step <= 9:
                    nxt = value + step * unit
                    if prime[nxt]:
                        continue
                    if cost + nxt < best.get(nxt, float("inf")):
                        best[nxt] = cost + nxt
                        heapq.heappush(heap, (cost + nxt, nxt))
    return -1
