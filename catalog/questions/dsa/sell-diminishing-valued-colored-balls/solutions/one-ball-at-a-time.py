import heapq


def max_profit(inventory, orders):
    heap = [-count for count in inventory]
    heapq.heapify(heap)
    total = 0
    for _ in range(orders):
        top = -heapq.heappop(heap)
        total += top
        heapq.heappush(heap, -(top - 1))
    return total % (10 ** 9 + 7)
