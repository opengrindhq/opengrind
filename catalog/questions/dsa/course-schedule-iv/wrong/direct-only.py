def check_if_prerequisite(num_courses: int, prerequisites: list[list[int]], queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: only direct prerequisites count, so chains of several courses are missed.
    direct = {(a, b) for a, b in prerequisites}
    return [(u, v) in direct for u, v in queries]
