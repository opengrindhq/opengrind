def min_deletion_size(strs):
    deleted = 0
    for c in range(len(strs[0])):
        col = [w[c] for w in strs]
        if any(col[i] > col[i + 1] for i in range(len(col) - 1)):
            deleted += 1
    return deleted
