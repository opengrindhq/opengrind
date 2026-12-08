def count_squares(xs: list[int], ys: list[int]) -> int:
    pts = set(zip(xs, ys))
    count = 0
    for x1, y1 in pts:
        for x2, y2 in pts:
            if (x1, y1) == (x2, y2):
                continue
            dx, dy = x2 - x1, y2 - y1
            # Each square is found once for each of its four sides, walked in one direction.
            if (x1 - dy, y1 + dx) in pts and (x2 - dy, y2 + dx) in pts:
                count += 1
    return count // 4
