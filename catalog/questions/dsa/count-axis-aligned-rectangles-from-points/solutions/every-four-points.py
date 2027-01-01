def count_rectangles(points: list[list[int]]) -> int:
    n = len(points)
    total = 0
    for a in range(n - 3):
        for b in range(a + 1, n - 2):
            for c in range(b + 1, n - 1):
                for d in range(c + 1, n):
                    xs = sorted([points[a][0], points[b][0], points[c][0], points[d][0]])
                    ys = sorted([points[a][1], points[b][1], points[c][1], points[d][1]])
                    # Two corners share each x value and two share each y value.
                    pairs_up = xs[0] == xs[1] and xs[2] == xs[3] and ys[0] == ys[1] and ys[2] == ys[3]
                    if pairs_up:
                        total += 1
    return total
