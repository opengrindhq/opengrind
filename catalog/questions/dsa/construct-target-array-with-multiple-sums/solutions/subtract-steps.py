import heapq


def is_possible(target):
    if len(target) == 1:
        return target[0] == 1
    heap = [-value for value in target]  # heapq puts the smallest first, so each entry goes in as its negative
    heapq.heapify(heap)
    total = sum(target)
    while True:
        largest = -heapq.heappop(heap)
        rest = total - largest
        if largest == 1 or rest == 1:
            return True
        if largest <= rest:
            return False
        earlier = largest - rest  # what the entry held before its last move
        total = rest + earlier
        heapq.heappush(heap, -earlier)
