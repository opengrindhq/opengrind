def max_path_length(coordinates: list[list[int]], k: int) -> int:
    n = len(coordinates)
    ys = sorted({y for _, y in coordinates})
    m = len(ys)
    rank = {y: i + 1 for i, y in enumerate(ys)}
    order = sorted(range(n), key=lambda i: coordinates[i][0])
    low_first = [rank[y] for _, y in coordinates]
    high_first = [m + 1 - r for r in low_first]

    counts = []  # first the longest path ending at each point, then the longest starting there
    for sweep, key_rank in ((order, low_first), (order[::-1], high_first)):
        # Points with the same x are handled together, so a stored point always has another x.
        # The tree gives the longest stored path among the points with a smaller rank.
        tree = [0] * (m + 1)
        best = [0] * n
        start = 0
        while start < n:
            end = start
            x = coordinates[sweep[start]][0]
            while end < n and coordinates[sweep[end]][0] == x:
                end += 1
            for t in range(start, end):
                p = sweep[t]
                r = key_rank[p]
                longest = 0  # among the stored points with a smaller rank
                i = r - 1
                while i > 0:
                    longest = max(longest, tree[i])
                    i -= i & -i
                best[p] = longest + 1
            for t in range(start, end):
                p = sweep[t]
                i = key_rank[p]
                while i <= m:
                    tree[i] = max(tree[i], best[p])
                    i += i & -i
            start = end
        counts.append(best)

    before, after = counts
    return before[k] + after[k] - 1
