from collections import deque


def find_order(num_courses, prerequisites):
    # Wrong on purpose: reads each pair backwards, so the course that needs another is taken first.
    waiting = [0] * num_courses
    unlocks = [[] for _ in range(num_courses)]
    for a, b in prerequisites:
        waiting[b] += 1
        unlocks[a].append(b)
    ready = deque(c for c in range(num_courses) if waiting[c] == 0)
    order = []
    while ready:
        c = ready.popleft()
        order.append(c)
        for nxt in unlocks[c]:
            waiting[nxt] -= 1
            if waiting[nxt] == 0:
                ready.append(nxt)
    return order if len(order) == num_courses else []
