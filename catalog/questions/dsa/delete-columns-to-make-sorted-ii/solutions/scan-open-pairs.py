def min_deletion_size(strs):
    n, m = len(strs), len(strs[0])
    open_pair = [True] * (n - 1)  # open_pair[i]: words i and i + 1 are not yet in order
    deleted = 0
    for c in range(m):
        col = [w[c] for w in strs]
        if any(open_pair[i] and col[i] > col[i + 1] for i in range(n - 1)):
            deleted += 1
            continue
        for i in range(n - 1):
            if col[i] < col[i + 1]:
                open_pair[i] = False
    return deleted
