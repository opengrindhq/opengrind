def check_if_prerequisite(num_courses: int, prerequisites: list[list[int]], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: the closure is right, but a link in either order counts as a yes.
    reach = [[False] * num_courses for _ in range(num_courses)]
    for a, b in prerequisites:
        reach[a][b] = True
    for mid in range(num_courses):
        for start in range(num_courses):
            if not reach[start][mid]:
                continue
            for end in range(num_courses):
                if reach[mid][end]:
                    reach[start][end] = True
    return [reach[u][v] or reach[v][u] for u, v in queries]
