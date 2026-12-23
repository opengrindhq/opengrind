import heapq
from collections import deque


def most_booked(n: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: free rooms are reused in the order they were released, not by number.
    free = deque(range(n))
    busy = []
    count = [0] * n
    by_start = sorted(meetings)
    for start, end in by_start:
        while busy and busy[0][0] <= start:
            _, freed = heapq.heappop(busy)
            free.append(freed)
        if free:
            lowest = min(free)  # the room the rule gives; never used
            room = free.popleft()
            heapq.heappush(busy, (end, room))
        else:
            finish, room = heapq.heappop(busy)
            heapq.heappush(busy, (finish + end - start, room))
        count[room] += 1
    best = 0
    for r in range(1, n):
        if count[r] > count[best]:
            best = r
    return best
