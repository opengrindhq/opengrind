import heapq


def most_booked(n: int, meetings: list[list[int]]) -> int:
    free = list(range(n))  # unused rooms, lowest number first
    busy = []  # (finish time, room) for rooms in use
    count = [0] * n
    for start, end in sorted(meetings):
        while busy and busy[0][0] <= start:
            _, room = heapq.heappop(busy)
            heapq.heappush(free, room)
        if free:
            room = heapq.heappop(free)
            heapq.heappush(busy, (end, room))
        else:
            # Every room is busy: the meeting starts when the first one frees and keeps its length.
            finish, room = heapq.heappop(busy)
            heapq.heappush(busy, (finish + end - start, room))
        count[room] += 1
    best = 0
    for room in range(n):
        if count[room] > count[best]:
            best = room
    return best
