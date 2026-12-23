import heapq


def most_booked(n: int, meetings: list[list[int]]) -> int:
    free_rooms = list(range(n))  # unused rooms, lowest number first
    busy = []  # (finish time, room) for rooms in use, earliest finish first
    count = [0] * n
    by_start = sorted(meetings)
    for start, end in by_start:
        while busy and busy[0][0] <= start:
            _, freed = heapq.heappop(busy)
            heapq.heappush(free_rooms, freed)
        length = end - start
        if free_rooms:
            begins = start
            room = heapq.heappop(free_rooms)
        else:
            # Every room is busy: the meeting begins when the first one finishes.
            begins, room = heapq.heappop(busy)
        finish = begins + length
        heapq.heappush(busy, (finish, room))
        count[room] += 1
    best = 0
    for r in range(1, n):
        if count[r] > count[best]:
            best = r
    return best
