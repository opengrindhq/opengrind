def can_finish(num_courses, prerequisites):
    # Wrong on purpose: only the courses free at the start are queued, so later ones are never counted.
    waiting = [0] * num_courses
    unlocks = [[] for _ in range(num_courses)]
    for course, needed in prerequisites:
        waiting[course] += 1
        unlocks[needed].append(course)
    ready = [c for c in range(num_courses) if waiting[c] == 0]
    done = 0
    while ready:
        c = ready.pop()
        done += 1
        for nxt in unlocks[c]:
            waiting[nxt] -= 1
    return done == num_courses
