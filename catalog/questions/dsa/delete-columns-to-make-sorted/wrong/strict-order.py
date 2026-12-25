def min_deletion_size(strs):
    # Wrong on purpose: a letter equal to the one above counts as a drop.
    deleted = 0
    for col in range(len(strs[0])):
        for row in range(1, len(strs)):
            above = strs[row - 1][col]
            letter = strs[row][col]
            if letter <= above:
                deleted += 1
                break
    return deleted
