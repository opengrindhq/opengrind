def max_points(points: list[list[int]]) -> int:
    n = len(points[0])
    best = list(points[0])
    for row in points[1:]:
        # from_left[c]: best score carried into column c from the left, paying one per column.
        from_left = [0] * n
        from_left[0] = best[0]
        for c in range(1, n):
            from_left[c] = max(best[c], from_left[c - 1] - 1)
        # from_right[c]: the same, carried from the right.
        from_right = [0] * n
        from_right[n - 1] = best[n - 1]
        for c in range(n - 2, -1, -1):
            from_right[c] = max(best[c], from_right[c + 1] - 1)
        best = [row[c] + max(from_left[c], from_right[c]) for c in range(n)]
    return max(best)
