def min_deletion_size(strs):
    m = len(strs[0])
    columns = [[row[c] for row in strs] for c in range(m)]
    longest = [1] * m
    for j in range(m):
        for i in range(j):
            if all(x <= y for x, y in zip(columns[i], columns[j])) and longest[i] + 1 > longest[j]:
                longest[j] = longest[i] + 1
    return m - max(longest)
