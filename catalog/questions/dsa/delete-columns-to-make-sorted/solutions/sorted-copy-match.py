def min_deletion_size(strs):
    deleted = 0
    for col in range(len(strs[0])):
        column = "".join(word[col] for word in strs)
        in_order = "".join(sorted(column))
        if column != in_order:
            deleted += 1
    return deleted
