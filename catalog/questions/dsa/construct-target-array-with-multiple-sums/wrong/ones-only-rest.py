import heapq


def is_possible(target):
    # Wrong on purpose: says no to every remainder of 0, even when the others add up to 1.
    if len(target) == 1:
        return target[0] == 1
    heap = [-value for value in target]
    heapq.heapify(heap)
    total = sum(target)
    while True:
        largest = -heapq.heappop(heap)
        rest = total - largest
        if largest == 1:
            return True
        if largest <= rest or largest % rest == 0:
            return False
        remainder = largest % rest
        total = rest + remainder
        heapq.heappush(heap, -remainder)
