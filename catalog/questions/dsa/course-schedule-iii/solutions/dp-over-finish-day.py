def schedule_course(courses):
    courses = sorted(courses, key=lambda c: c[1])
    limit = max(last_day for _, last_day in courses)
    # best[t]: the most courses that take exactly t days in total with every last day met, or -1 if none.
    best = [-1] * (limit + 1)
    best[0] = 0
    for duration, last_day in courses:
        for t in range(min(last_day, limit), duration - 1, -1):
            if best[t - duration] >= 0:
                best[t] = max(best[t], best[t - duration] + 1)
    return max(best)
