import heapq


def min_cost_cover(n: int, orders: list[list[int]]) -> int:
    starts = [[] for _ in range(n)]
    for left, right, cost in orders:
        starts[left].append((cost, right))
    best = [0] * (n + 1)
    heap = []
    for k in range(1, n + 1):
        pos = k - 1
        for cost, right in starts[pos]:
            heapq.heappush(heap, (best[pos] + cost, right))
        while heap[0][1] < pos:
            heapq.heappop(heap)
        best[k] = heap[0][0]
    return best[n]
