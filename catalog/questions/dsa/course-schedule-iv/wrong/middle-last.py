def check_if_prerequisite(num_courses: int, prerequisites: list[list[int]], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: the middle course is the innermost loop, so a chain that needs a later pair is missed.
    reach = [[False] * num_courses for _ in range(num_courses)]
    for a, b in prerequisites:
        reach[a][b] = True
    for start in range(num_courses):
        for end in range(num_courses):
            for mid in range(num_courses):
                if reach[start][mid] and reach[mid][end]:
                    reach[start][end] = True
    return [reach[u][v] for u, v in queries]
