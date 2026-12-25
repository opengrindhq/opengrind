def min_deletion_size(strs):
    # Wrong on purpose: only compares the top letter and the bottom letter of each column.
    deleted = 0
    for col in range(len(strs[0])):
        top = strs[0][col]
        bottom = strs[-1][col]
        if top > bottom:
            deleted += 1
    return deleted
