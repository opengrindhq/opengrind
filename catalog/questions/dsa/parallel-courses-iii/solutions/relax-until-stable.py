def minimum_time(n, relations, time):
    finish = list(time)  # finish[i] is the earliest month course i + 1 can finish, as far as known so far
    changed = True
    while changed:
        changed = False
        for before, course in relations:
            candidate = finish[before - 1] + time[course - 1]
            if candidate > finish[course - 1]:
                finish[course - 1] = candidate
                changed = True
    return max(finish)
