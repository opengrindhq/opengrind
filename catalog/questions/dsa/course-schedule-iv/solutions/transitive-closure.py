def check_if_prerequisite(num_courses: int, prerequisites: list[list[int]], queries: list[list[int]]) -> list[bool]:
    reach = [[False] * num_courses for _ in range(num_courses)]
    for a, b in prerequisites:
        reach[a][b] = True
    # Let each course take a turn as the middle stop: every course before it now reaches every course after it.
    for mid in range(num_courses):
        before = [course for course in range(num_courses) if reach[course][mid]]
        after = [course for course in range(num_courses) if reach[mid][course]]
        for start in before:
            for end in after:
                reach[start][end] = True
    return [reach[u][v] for u, v in queries]
