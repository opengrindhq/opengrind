def min_deletion_size(strs):
    m = len(strs[0])
    columns = [[row[c] for row in strs] for c in range(m)]
    longest = [1] * m
    for j in range(m):
        later = columns[j]
        for i in range(j):
            earlier = columns[i]
            fits = all(x <= y for x, y in zip(earlier, later))
            if fits:
                longest[j] = max(longest[j], longest[i] + 1)
    most = max(longest)
    return m - most
