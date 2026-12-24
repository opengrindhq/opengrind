def minimum_semesters(n, relations):
    unlocks = [[] for _ in range(n + 1)]
    waiting = [0] * (n + 1)  # how many prerequisites of each course are not taken yet
    for a, b in relations:
        unlocks[a].append(b)
        waiting[b] += 1
    ready = [c for c in range(1, n + 1) if waiting[c] == 0]
    semesters = 0
    taken = 0
    while ready:
        semesters += 1
        took = ready  # this semester takes everything that was ready when it began
        ready = []  # what opens now has to wait for the next semester
        for c in took:
            taken += 1
            for later in unlocks[c]:
                waiting[later] -= 1
                if waiting[later] == 0:
                    ready.append(later)
    # A course never taken waits on another one never taken, so there is a loop.
    return semesters if taken == n else -1
