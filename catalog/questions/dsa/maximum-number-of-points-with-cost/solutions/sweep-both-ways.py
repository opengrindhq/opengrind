def sweep_from_left(best: list[int]) -> list[int]:
    # from_left[c]: the most that can arrive in column c from itself or any column to its left.
    from_left = [0] * len(best)
    from_left[0] = best[0]
    for c in range(1, len(best)):
        arriving = from_left[c - 1] - 1  # one more column sideways, one point less
        from_left[c] = max(best[c], arriving)
    return from_left


def sweep_from_right(best: list[int]) -> list[int]:
    # from_right[c]: the same, from itself or any column to its right.
    from_right = [0] * len(best)
    from_right[-1] = best[-1]
    for c in range(len(best) - 2, -1, -1):
        arriving = from_right[c + 1] - 1
        from_right[c] = max(best[c], arriving)
    return from_right


def max_points(points: list[list[int]]) -> int:
    n = len(points[0])
    best = list(points[0])  # best[c]: the highest score of a path that ends at column c
    for row in points[1:]:
        from_left = sweep_from_left(best)
        from_right = sweep_from_right(best)
        next_best = []
        for c in range(n):
            carried = max(from_left[c], from_right[c])
            next_best.append(row[c] + carried)
        best = next_best
    return max(best)
