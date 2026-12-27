from collections import deque


def k_empty_slots(bulbs: list[int], k: int) -> int:
    n = len(bulbs)
    day = [0] * (n + 1)  # day[p]: the day lamp p lights; place 0 is unused
    for d, p in enumerate(bulbs, 1):
        day[p] = d
    best = -1
    waiting = deque()  # lamps between the ends, their days rising from front to back
    for lamp in range(1, n):  # lamp is the last one between; the right end is next to it
        left, right = lamp - k, lamp + 1
        while waiting and day[waiting[-1]] > day[lamp]:
            beaten = waiting.pop()  # lights after lamp, and leaves sooner
        waiting.append(lamp)
        while waiting and waiting[0] <= left:
            expired = waiting.popleft()  # no longer between the ends
        if left >= 1:
            earliest = day[waiting[0]] if k > 0 else n + 1
            later = max(day[left], day[right])
            if earliest > later and (best == -1 or later < best):
                best = later
    return best
