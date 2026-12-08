import heapq


def smallest_chair(times: list[list[int]], target_friend: int) -> int:
    order = sorted(range(len(times)), key=lambda i: times[i][0])
    empty = []    # min-heap of chair numbers that are free
    seated = []   # min-heap of (leaving time, chair) for friends in the room
    next_new = 0
    for i in order:
        arrive, leave = times[i]
        while seated and seated[0][0] <= arrive:
            _, chair = heapq.heappop(seated)
            heapq.heappush(empty, chair)
        if empty:
            chair = heapq.heappop(empty)
        else:
            chair = next_new
            next_new += 1
        if i == target_friend:
            return chair
        heapq.heappush(seated, (leave, chair))
    return -1
