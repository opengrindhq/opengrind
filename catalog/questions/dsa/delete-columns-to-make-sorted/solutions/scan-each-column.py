def min_deletion_size(strs):
    deleted = 0
    for col in range(len(strs[0])):
        for row in range(1, len(strs)):
            if strs[row][col] < strs[row - 1][col]:
                deleted += 1
                break
    return deleted
