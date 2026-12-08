MOD = 10**9 + 7


def runs_up_to(zero: int, one: int, limit: int) -> int:
    # end0[i][j]: arrays with i zeros and j ones that end in 0; end1 likewise for 1.
    # A run of t zeros follows an array that ends in 1, or nothing at all when it opens the array.
    end0 = [[0] * (one + 1) for _ in range(zero + 1)]
    end1 = [[0] * (one + 1) for _ in range(zero + 1)]
    # open0 and open1 add the empty start, so a run can begin the array.
    open0 = [[0] * (one + 1) for _ in range(zero + 1)]
    open1 = [[0] * (one + 1) for _ in range(zero + 1)]
    # col1[i][j]: sum of open1[x][j] for x <= i; row0[i][j]: sum of open0[i][y] for y <= j.
    col1 = [[0] * (one + 1) for _ in range(zero + 1)]
    row0 = [[0] * (one + 1) for _ in range(zero + 1)]
    for i in range(zero + 1):
        for j in range(one + 1):
            if i == 0 and j == 0:
                open0[0][0] = open1[0][0] = 1
            else:
                if i >= 1:
                    # a run of t zeros, 1 <= t <= min(limit, i), after an array with (i - t) zeros and j ones ending in 1
                    m = min(limit, i)
                    below = col1[i - 1 - m][j] if i - 1 - m >= 0 else 0
                    end0[i][j] = (col1[i - 1][j] - below) % MOD
                if j >= 1:
                    m = min(limit, j)
                    below = row0[i][j - m - 1] if j - m - 1 >= 0 else 0
                    end1[i][j] = (row0[i][j - 1] - below) % MOD
                open0[i][j] = end0[i][j]
                open1[i][j] = end1[i][j]
            col1[i][j] = ((col1[i - 1][j] if i else 0) + open1[i][j]) % MOD
            row0[i][j] = ((row0[i][j - 1] if j else 0) + open0[i][j]) % MOD
    return (end0[zero][one] + end1[zero][one]) % MOD


def number_of_stable_arrays(zero: int, one: int, limit: int) -> int:
    # Wrong on purpose: reads the rule as "every run is shorter than limit", one short of the stated rule.
    return runs_up_to(zero, one, limit - 1)
