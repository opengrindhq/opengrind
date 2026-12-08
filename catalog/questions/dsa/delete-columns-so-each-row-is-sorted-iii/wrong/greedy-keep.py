def min_deletion_size(strs):
    # Wrong on purpose: keep each column that fits after the last kept column, and never revisit a choice.
    m = len(strs[0])
    kept = []
    for c in range(m):
        if not kept or all(row[kept[-1]] <= row[c] for row in strs):
            kept.append(c)
    return m - len(kept)
