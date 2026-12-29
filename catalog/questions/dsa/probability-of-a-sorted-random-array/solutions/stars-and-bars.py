def sorted_chances(n_values: list[int], m_values: list[int]) -> list[int]:
    MOD = 10**9 + 7

    answers = []
    for n, m in zip(n_values, m_values):
        # Sorted arrays of n values below m are rows of n stars and m - 1 bars: C(n + m - 1, n) of them.
        ways = 1
        for i in range(1, n + 1):
            places = m - 1 + i  # where star i can go; each longer row is then made i times
            ways = ways * places % MOD * pow(i, MOD - 2, MOD) % MOD
        total = pow(m, n, MOD)
        answers.append(ways * pow(total, MOD - 2, MOD) % MOD)
    return answers
