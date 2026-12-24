def schedule_course(courses: list[list[int]]) -> int:
    courses = sorted(courses, key=lambda c: c[1])
    limit = courses[-1][1]  # the latest last day
    # best[t]: the most courses that take exactly t days in total with every last day met, or -1 if none.
    best = [-1] * (limit + 1)
    best[0] = 0
    for duration, last_day in courses:
        for t in range(last_day, duration - 1, -1):  # downward, so a course is never counted twice
            before = t - duration
            if best[before] >= 0:
                best[t] = max(best[t], best[before] + 1)
    return max(best)
