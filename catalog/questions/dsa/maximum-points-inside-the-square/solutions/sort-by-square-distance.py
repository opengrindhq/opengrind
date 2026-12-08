def max_points_inside_square(points: list[list[int]], s: str) -> int:
    n = len(points)
    # A square centred at the origin with half-side d holds a point when its larger absolute coordinate is at most d.
    dist = [max(abs(x), abs(y)) for x, y in points]
    order = sorted(range(n), key=lambda i: dist[i])
    taken = set()
    count = 0
    i = 0
    while i < n:
        # Points at the same distance enter the square together.
        j = i
        while j < n and dist[order[j]] == dist[order[i]]:
            j += 1
        tags = [s[order[t]] for t in range(i, j)]
        if len(set(tags)) != len(tags) or any(tag in taken for tag in tags):
            return count
        taken.update(tags)
        count += len(tags)
        i = j
    return count
