import heapq


def schedule_course(courses):
    total = 0
    taken = []  # a max-heap of durations, stored as negatives
    for duration, last_day in sorted(courses, key=lambda c: c[1]):
        heapq.heappush(taken, -duration)
        total += duration
        if total > last_day:
            total += heapq.heappop(taken)  # the longest course so far comes off
    return len(taken)
