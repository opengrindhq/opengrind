import heapq


def most_booked(n: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: on a tie, the highest-numbered room wins.
    free = list(range(n))
    busy = []
    count = [0] * n
    for start, end in sorted(meetings):
        while busy and busy[0][0] <= start:
            _, room = heapq.heappop(busy)
            heapq.heappush(free, room)
        if free:
            room = heapq.heappop(free)
            heapq.heappush(busy, (end, room))
        else:
            finish, room = heapq.heappop(busy)
            heapq.heappush(busy, (finish + end - start, room))
        count[room] += 1
    best = 0
    for room in range(n):
        if count[room] >= count[best]:
            best = room
    return best
