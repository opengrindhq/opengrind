import heapq


def is_possible(target):
    if len(target) == 1:
        return target[0] == 1
    heap = [-value for value in target]
    heapq.heapify(heap)
    total = sum(target)
    while True:
        largest = -heapq.heappop(heap)
        rest = total - largest
        if largest == 1 or rest == 1:
            return True
        if largest <= rest or largest % rest == 0:
            return False
        largest %= rest
        total = rest + largest
        heapq.heappush(heap, -largest)
