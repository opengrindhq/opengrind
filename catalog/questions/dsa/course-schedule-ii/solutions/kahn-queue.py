from collections import deque


def find_order(num_courses, prerequisites):
    waiting = [0] * num_courses  # prerequisites not yet taken, per course
    unlocks = [[] for _ in range(num_courses)]
    for a, b in prerequisites:
        waiting[a] += 1
        unlocks[b].append(a)
    ready = deque(c for c in range(num_courses) if waiting[c] == 0)
    order = []
    while ready:
        c = ready.popleft()
        order.append(c)
        for nxt in unlocks[c]:
            waiting[nxt] -= 1
            if waiting[nxt] == 0:
                ready.append(nxt)
    # Courses left out of the order are stuck in a loop.
    return order if len(order) == num_courses else []
