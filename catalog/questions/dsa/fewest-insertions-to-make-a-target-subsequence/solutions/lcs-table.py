def fewest_insertions(target, arr):
    m = len(target)
    kept = [0] * (m + 1)  # kept[j]: longest common subsequence of the values read so far and target[:j]
    for value in arr:
        row = [0] * (m + 1)
        for j in range(1, m + 1):
            if target[j - 1] == value:
                row[j] = kept[j - 1] + 1
            else:
                row[j] = max(kept[j], row[j - 1])
        kept = row
    return m - kept[m]
