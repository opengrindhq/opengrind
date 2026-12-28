import heapq


def eaten_apples(apples, days):
    # Each entry is [rot day, apples left in that batch]; the batch that rots soonest is on top.
    heap = []
    eaten = 0
    day = 0
    n = len(apples)
    while day < n or heap:
        if day < n and apples[day] > 0:
            heapq.heappush(heap, [day + days[day], apples[day]])
        while heap and heap[0][0] <= day:
            heapq.heappop(heap)
        if heap:
            rot = heap[0][0]
            left = heap[0][1] - 1
            heap[0] = [rot, left]
            eaten += 1
            if left == 0:
                heapq.heappop(heap)
        day += 1
    return eaten
