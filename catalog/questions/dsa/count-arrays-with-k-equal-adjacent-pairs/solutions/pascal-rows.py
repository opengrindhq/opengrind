def count_good_arrays(n, m, k):
    MOD = 10**9 + 7
    fills = m * pow(m - 1, n - 1 - k, MOD) % MOD
    # row[copies]: the ways to choose that many copying positions out of the spots so far.
    row = [1]
    for spots in range(1, n):
        grown = []
        for copies in range(min(spots, k) + 1):
            if_changes = row[copies] if copies < spots else 0
            if_copies = row[copies - 1] if copies > 0 else 0
            shapes = (if_changes + if_copies) % MOD
            grown.append(shapes)
        row = grown
    return row[k] * fills % MOD
