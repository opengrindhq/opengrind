def can_finish(num_courses, prerequisites):
    waiting = [0] * num_courses  # how many unfinished courses each one still needs
    unlocks = [[] for _ in range(num_courses)]
    for course, needed in prerequisites:
        waiting[course] += 1
        unlocks[needed].append(course)
    ready = [c for c in range(num_courses) if waiting[c] == 0]
    done = 0
    while ready:
        taken = ready.pop()
        done += 1
        freed = []
        for later in unlocks[taken]:
            waiting[later] -= 1
            if waiting[later] == 0:
                freed.append(later)
        ready.extend(freed)
    return done == num_courses
