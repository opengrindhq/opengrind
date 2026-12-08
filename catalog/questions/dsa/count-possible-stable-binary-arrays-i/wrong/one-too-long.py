def number_of_stable_arrays(zero: int, one: int, limit: int) -> int:
    # Wrong on purpose: an off-by-one lets a block run one longer than `limit`.
    limit = limit + 1
    MOD = 10**9 + 7
    end0 = [[0] * (one + 1) for _ in range(zero + 1)]
    end1 = [[0] * (one + 1) for _ in range(zero + 1)]
    col1 = [[0] * (one + 1) for _ in range(zero + 1)]
    row0 = [[0] * (one + 1) for _ in range(zero + 1)]
    for i in range(zero + 1):
        for j in range(one + 1):
            if i > 0:
                back = min(i, limit)
                s = col1[i - 1][j] - (col1[i - back - 1][j] if i - back - 1 >= 0 else 0)
                end0[i][j] = (s + (1 if j == 0 and i <= limit else 0)) % MOD
            if j > 0:
                back = min(j, limit)
                s = row0[i][j - 1] - (row0[i][j - back - 1] if j - back - 1 >= 0 else 0)
                end1[i][j] = (s + (1 if i == 0 and j <= limit else 0)) % MOD
            col1[i][j] = ((col1[i - 1][j] if i > 0 else 0) + end1[i][j]) % MOD
            row0[i][j] = ((row0[i][j - 1] if j > 0 else 0) + end0[i][j]) % MOD
    return (end0[zero][one] + end1[zero][one]) % MOD
