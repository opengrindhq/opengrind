def count_good_arrays(n, m, k):
    MOD = 10**9 + 7
    spots = n - 1
    changes = spots - k
    # shapes = spots! / (k! * changes!), with the division done by a modular inverse.
    orders = 1
    for placed in range(2, spots + 1):
        orders = orders * placed % MOD
    repeats = 1
    for copy in range(2, k + 1):
        repeats = repeats * copy % MOD
    for change in range(2, changes + 1):
        repeats = repeats * change % MOD
    undo = pow(repeats, MOD - 2, MOD)
    shapes = orders * undo % MOD
    fills = m * pow(m - 1, changes, MOD) % MOD
    answer = shapes * fills % MOD
    return answer
