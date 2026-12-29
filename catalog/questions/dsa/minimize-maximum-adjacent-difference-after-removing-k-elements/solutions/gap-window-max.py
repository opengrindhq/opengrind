from collections import deque


def min_max_gap(values: list[int], k: int) -> int:
    n = len(values)
    width = n - k - 1  # the n - k values kept have this many gaps between them
    gaps = [values[i + 1] - values[i] for i in range(n - 1)]
    waiting = deque()  # positions of gaps that can still be a largest, decreasing from front to back
    best = float("inf")
    for i, gap in enumerate(gaps):
        start = max(0, i - width + 1)  # the window is start..i
        while waiting and gaps[waiting[-1]] <= gap:
            beaten = waiting.pop()  # no larger than gap, and it leaves sooner
        waiting.append(i)
        if waiting[0] < start:
            expired = waiting.popleft()  # it has left the window
        if i >= width - 1:
            front = waiting[0]
            best = min(best, largest := gaps[front])
    return best
