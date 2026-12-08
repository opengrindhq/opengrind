from collections import deque


def minimum_time(n, relations, time):
    after = [[] for _ in range(n + 1)]
    waiting = [0] * (n + 1)  # prerequisites not yet finished
    for before, course in relations:
        after[before].append(course)
        waiting[course] += 1
    ready_at = [0] * (n + 1)  # the latest finish month among the finished prerequisites
    queue = deque(c for c in range(1, n + 1) if waiting[c] == 0)
    latest = 0
    while queue:
        course = queue.popleft()
        finish = ready_at[course] + time[course - 1]
        latest = max(latest, finish)
        for nxt in after[course]:
            ready_at[nxt] = max(ready_at[nxt], finish)
            waiting[nxt] -= 1
            if waiting[nxt] == 0:
                queue.append(nxt)
    return latest
