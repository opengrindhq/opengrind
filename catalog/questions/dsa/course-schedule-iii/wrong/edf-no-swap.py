def schedule_course(courses):
    # Wrong on purpose: take courses in order of last day, but never give one up once it is taken.
    courses = sorted(courses, key=lambda c: c[1])
    total, count = 0, 0
    for duration, last_day in courses:
        needed = total + duration
        if needed <= last_day:
            total = needed
            count += 1
    return count
