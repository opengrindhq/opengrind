import heapq


def min_cost_cover(n: int, orders: list[list[int]]) -> int:
    starts = [[] for _ in range(n)]
    for left, right, cost in orders:
        starts[left].append((cost, right))
    best = [float("inf")] * (n + 1)  # best[k]: the cheapest way to serve the first k dishes
    best[0] = 0
    heap = []  # (total, right) of the orders that have started
    for k in range(1, n + 1):
        dish = k - 1
        for cost, right in starts[dish]:
            total = best[dish] + cost
            heapq.heappush(heap, (total, right))
        # An order that ended before this dish can't serve it or any later one.
        while heap[0][1] < dish:
            expired = heapq.heappop(heap)
        best[k] = cheapest = heap[0][0]
    return best[n]
