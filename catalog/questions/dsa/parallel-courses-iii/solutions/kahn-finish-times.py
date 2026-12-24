from collections import deque


def minimum_time(n, relations, time):
    after = [[] for _ in range(n + 1)]
    waiting = [0] * (n + 1)  # prerequisites not yet finished
    for before, course in relations:
        after[before].append(course)
        waiting[course] += 1
    ready_at = [0] * (n + 1)  # the latest finish month among the finished prerequisites
    ready = deque(c for c in range(1, n + 1) if waiting[c] == 0)
    latest = 0
    while ready:
        course = ready.popleft()
        start = ready_at[course]
        finish = start + time[course - 1]
        latest = max(latest, finish)
        for later in after[course]:
            ready_at[later] = max(ready_at[later], finish)
            waiting[later] -= 1
            if waiting[later] == 0:
                ready.append(later)
    return latest
