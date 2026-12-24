def schedule_course(courses):
    # Wrong on purpose: take the shortest courses first, skipping any that would finish late.
    courses = sorted(courses, key=lambda c: c[0])
    total, count = 0, 0
    for duration, last_day in courses:
        needed = total + duration
        if needed <= last_day:
            total = needed
            count += 1
    return count
