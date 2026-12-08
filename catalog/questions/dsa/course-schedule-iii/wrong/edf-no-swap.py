def schedule_course(courses):
    # Wrong on purpose: take courses in order of last day, but never give one up once it is taken.
    total, count = 0, 0
    for duration, last_day in sorted(courses, key=lambda c: c[1]):
        if total + duration <= last_day:
            total += duration
            count += 1
    return count
