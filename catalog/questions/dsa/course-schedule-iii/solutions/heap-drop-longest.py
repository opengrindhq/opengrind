import heapq


def schedule_course(courses: list[list[int]]) -> int:
    courses = sorted(courses, key=lambda c: c[1])
    taken = []  # a max-heap: heapq puts the smallest first, so each duration goes in behind its negative
    total = 0  # days used by the courses taken
    for duration, last_day in courses:
        heapq.heappush(taken, (-duration, duration))
        needed = total + duration
        total = needed
        if needed > last_day:
            longest = heapq.heappop(taken)[1]  # may be the course just added
            total = needed - longest
    return len(taken)
