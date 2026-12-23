import heapq


def most_booked(n: int, meetings: list[list[int]]) -> int:
    # Wrong on purpose: a waiting meeting keeps its original end time instead of its length.
    free = list(range(n))
    busy = []
    count = [0] * n
    by_start = sorted(meetings)
    for start, end in by_start:
        while busy and busy[0][0] <= start:
            _, freed = heapq.heappop(busy)
            heapq.heappush(free, freed)
        if free:
            begins = start
            room = heapq.heappop(free)
        else:
            begins, room = heapq.heappop(busy)
        needs_until = begins + end - start  # when the meeting is really over; never used
        heapq.heappush(busy, (end, room))
        count[room] += 1
    best = 0
    for r in range(1, n):
        if count[r] > count[best]:
            best = r
    return best
