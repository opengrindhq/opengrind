def range_add_queries(n, queries):
    # diff holds four marks for each rectangle, with a spare row and column for the marks past the edge.
    diff = [[0] * (n + 1) for _ in range(n + 1)]
    for r1, c1, r2, c2 in queries:
        diff[r1][c1] += 1
        diff[r1][c2 + 1] -= 1
        diff[r2 + 1][c1] -= 1
        diff[r2 + 1][c2 + 1] += 1
    # Turn the marks into counts: a cell's count is its own mark plus every mark above it, left of it, or both.
    for r in range(n + 1):
        for c in range(n + 1):
            if r:
                diff[r][c] += diff[r - 1][c]
            if c:
                diff[r][c] += diff[r][c - 1]
            if r and c:
                # The count above and the count on the left both hold this one, so take it off once.
                diff[r][c] -= diff[r - 1][c - 1]
    return [row[:n] for row in diff[:n]]
