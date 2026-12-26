def min_deletion_size(strs):
    deleted = 0
    for col in range(len(strs[0])):
        for row in range(1, len(strs)):
            above = strs[row - 1][col]
            letter = strs[row][col]
            if letter < above:
                deleted += 1
                break
    return deleted
