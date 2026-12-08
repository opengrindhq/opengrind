def find_circle_num(is_connected: list[list[int]]) -> int:
    # Wrong on purpose: assumes the links form a forest, so every link joins two provinces.
    n = len(is_connected)
    links = sum(is_connected[i][j] for i in range(n) for j in range(i + 1, n))
    return n - links
