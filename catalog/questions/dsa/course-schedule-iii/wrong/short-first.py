def schedule_course(courses):
    # Wrong on purpose: take the shortest courses first, skipping any that would finish late.
    total, count = 0, 0
    for duration, last_day in sorted(courses, key=lambda c: c[0]):
        if total + duration <= last_day:
            total += duration
            count += 1
    return count
