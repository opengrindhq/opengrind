import heapq


def k_max_sum_combinations(a: list[int], b: list[int], k: int) -> list[int]:
    a = sorted(a)
    b = sorted(b)
    n = len(a)
    # Start every row at its largest partner, then walk each row down one step at a time.
    heads = [a[i] + b[n - 1] for i in range(n)]
    heap = [(-heads[i], i, n - 1) for i in range(n)]
    heapq.heapify(heap)
    out = []
    for _ in range(k):
        neg, i, j = heapq.heappop(heap)
        best = -neg
        out.append(best)
        if j > 0:
            partner = b[j - 1]
            lower = a[i] + partner
            heapq.heappush(heap, (-lower, i, j - 1))
    return out
