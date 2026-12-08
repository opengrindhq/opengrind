from collections import deque


def min_max_gap(values: list[int], k: int) -> int:
    n = len(values)
    width = n - k - 1
    gaps = [values[i + 1] - values[i] for i in range(n - 1)]
    best = None
    dq = deque()
    for i, g in enumerate(gaps):
        while dq and gaps[dq[-1]] <= g:
            dq.pop()
        dq.append(i)
        if dq[0] <= i - width:
            dq.popleft()
        if i >= width - 1:
            top = gaps[dq[0]]
            if best is None or top < best:
                best = top
    return best
