def minimum_time(n, relations, time):
    prerequisites = [[] for _ in range(n + 1)]
    for before, course in relations:
        prerequisites[course].append(before)
    answer = 0
    for course in range(1, n + 1):
        wait = max((time[p - 1] for p in prerequisites[course]), default=0)
        answer = max(answer, time[course - 1] + wait)
    return answer
