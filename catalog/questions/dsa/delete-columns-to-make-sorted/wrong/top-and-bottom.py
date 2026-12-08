def min_deletion_size(strs):
    # Wrong on purpose: only compares the top letter and the bottom letter of each column.
    deleted = 0
    for col in range(len(strs[0])):
        if strs[0][col] > strs[-1][col]:
            deleted += 1
    return deleted
