def min_deletion_size(strs):
    deleted = 0
    for col in range(len(strs[0])):
        column = "".join(word[col] for word in strs)
        if column != "".join(sorted(column)):
            deleted += 1
    return deleted
