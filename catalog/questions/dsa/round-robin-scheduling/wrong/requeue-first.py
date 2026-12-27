from collections import deque


def round_robin(arrival: list[int], burst: list[int], quantum: int) -> list[int]:
    # Wrong on purpose: the unfinished process goes to the back before new arrivals are admitted.
    n = len(arrival)
    order = sorted(range(n), key=lambda i: (arrival[i], i))
    remaining = list(burst)
    done = [0] * n
    line = deque()
    now = 0
    p = 0
    while p < n or line:
        if not line:
            now = max(now, arrival[order[p]])
        while p < n and arrival[order[p]] <= now:
            line.append(order[p])
            p += 1
        i = line.popleft()
        run = min(quantum, remaining[i])
        start = now
        now = start + run
        remaining[i] -= run
        if remaining[i] > 0:
            line.append(i)
        while p < n and arrival[order[p]] <= now:
            line.append(order[p])
            p += 1
        if remaining[i] == 0:
            done[i] = now
    return done
