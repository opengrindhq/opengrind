def value_after_k_seconds(n, k):
    MOD = 1000000007
    cells = [1] * n
    for second in range(1, k + 1):
        total = 0
        for i in range(n):
            left = total  # the cells before this one, already added up
            own = cells[i]  # this cell's value before this second
            total = (left + own) % MOD
            cells[i] = total
    return cells[n - 1]
