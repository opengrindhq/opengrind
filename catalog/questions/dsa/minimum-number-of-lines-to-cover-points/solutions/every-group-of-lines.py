def min_lines(points: list[list[int]]) -> int:
    n = len(points)
    if n == 1:
        return 1
    full = (1 << n) - 1
    # lines: every different line through two or more points, as the points on it, one bit for each
    lines = []
    for i in range(n):
        for j in range(i + 1, n):
            (x1, y1), (x2, y2) = points[i], points[j]
            line = sum(1 << k for k, (x, y) in enumerate(points)
                       if (x2 - x1) * (y - y1) == (y2 - y1) * (x - x1))
            if line not in lines:
                lines.append(line)

    def covers_all(start: int, left: int, group: list[int]) -> bool:
        # Is there a group with `left` more lines, taken from start onward, that misses no point?
        if left == 0:
            covered = 0
            for g in group:
                covered |= lines[g]
            missed = full & ~covered
            return missed == 0
        for g in range(start, len(lines)):
            if covers_all(g + 1, left - 1, group + [g]):
                return True
        return False

    size = 1
    while not covers_all(0, size, []):
        size += 1
    return size
