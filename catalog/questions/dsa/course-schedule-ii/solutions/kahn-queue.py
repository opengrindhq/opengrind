from collections import deque


def find_order(num_courses, prerequisites):
    waiting = [0] * num_courses  # how many untaken courses each one still needs
    unlocks = [[] for _ in range(num_courses)]
    for a, b in prerequisites:
        waiting[a] += 1
        unlocks[b].append(a)
    ready = deque(c for c in range(num_courses) if waiting[c] == 0)
    order = []
    while ready:
        course = ready.popleft()
        order.append(course)
        freed = []
        for later in unlocks[course]:
            waiting[later] -= 1
            if waiting[later] == 0:
                freed.append(later)
        ready.extend(freed)
    # A course left out waits on another one left out, so there is a loop.
    return order if len(order) == num_courses else []
