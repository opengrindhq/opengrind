def range_add_queries(n, queries):
    # Marks at the corners of each rectangle; two prefix sums turn the marks into the counts.
    diff = [[0] * (n + 1) for _ in range(n + 1)]
    for r1, c1, r2, c2 in queries:
        diff[r1][c1] += 1
        diff[r1][c2 + 1] -= 1
        diff[r2 + 1][c1] -= 1
        diff[r2 + 1][c2 + 1] += 1
    for r in range(n + 1):
        for c in range(n + 1):
            if r:
                diff[r][c] += diff[r - 1][c]
            if c:
                diff[r][c] += diff[r][c - 1]
            if r and c:
                diff[r][c] -= diff[r - 1][c - 1]
    return [row[:n] for row in diff[:n]]
