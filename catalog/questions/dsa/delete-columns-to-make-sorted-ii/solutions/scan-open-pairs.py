def min_deletion_size(strs):
    n, m = len(strs), len(strs[0])
    tied = [True] * (n - 1)  # tied[i]: words i and i + 1 match on every column kept so far
    deleted = 0
    for c in range(m):
        col = [w[c] for w in strs]
        breaks = False
        for i in range(n - 1):
            upper, lower = col[i], col[i + 1]
            if tied[i] and upper > lower:
                breaks = True
                break
        if breaks:
            deleted += 1
            continue
        for i in range(n - 1):
            if col[i] < col[i + 1]:
                tied[i] = False
    return deleted
