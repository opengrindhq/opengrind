from collections import deque


def k_empty_slots(bulbs: list[int], k: int) -> int:
    n = len(bulbs)
    day = [0] * n
    for d, p in enumerate(bulbs, 1):
        day[p - 1] = d
    best = -1
    window = deque()
    for j in range(n):
        while window and day[window[-1]] >= day[j]:
            window.pop()
        window.append(j)
        while window and window[0] < j - k + 1:
            window.popleft()
        a, b = j - k, j + 1
        if a >= 0 and b < n:
            lo = max(day[a], day[b])
            inner = day[window[0]] if k > 0 else n + 1
            if inner > lo and (best == -1 or lo < best):
                best = lo
    return best
