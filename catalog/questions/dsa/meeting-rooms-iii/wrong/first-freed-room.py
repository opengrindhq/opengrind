import heapq
from collections import deque


def most_booked(n: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: free rooms are reused in the order they were released, not by number.
    free = deque(range(n))
    busy = []
    count = [0] * n
    for start, end in sorted(meetings):
        while busy and busy[0][0] <= start:
            _, room = heapq.heappop(busy)
            free.append(room)
        if free:
            room = free.popleft()
            heapq.heappush(busy, (end, room))
        else:
            finish, room = heapq.heappop(busy)
            heapq.heappush(busy, (finish + end - start, room))
        count[room] += 1
    best = 0
    for room in range(n):
        if count[room] > count[best]:
            best = room
    return best
