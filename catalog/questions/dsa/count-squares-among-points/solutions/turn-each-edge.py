def count_squares(xs: list[int], ys: list[int]) -> int:
    n = len(xs)
    points = set(zip(xs, ys))
    count = 0
    for i in range(n):
        for j in range(n):
            if i == j:
                continue
            dx, dy = xs[j] - xs[i], ys[j] - ys[i]
            # A quarter turn to the left makes the step (dx, dy) into (-dy, dx).
            ax, ay = xs[i] - dy, ys[i] + dx
            bx, by = xs[j] - dy, ys[j] + dx
            found = (ax, ay) in points and (bx, by) in points
            if found:
                count += 1
    # Each square is found once for each of its four sides, walked in one direction.
    return count // 4
