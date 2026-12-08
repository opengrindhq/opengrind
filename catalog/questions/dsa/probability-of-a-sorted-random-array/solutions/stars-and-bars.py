def sorted_chances(n_values: list[int], m_values: list[int]) -> list[int]:
    MOD = 10**9 + 7

    def power(base, exp):
        result = 1
        base %= MOD
        while exp > 0:
            if exp & 1:
                result = result * base % MOD
            base = base * base % MOD
            exp >>= 1
        return result

    answers = []
    for n, m in zip(n_values, m_values):
        # Sorted arrays of n values below m: C(n + m - 1, n), built one factor at a time.
        ways = 1
        for i in range(1, n + 1):
            ways = ways * (m - 1 + i) % MOD * power(i, MOD - 2) % MOD
        total = power(m, n)
        answers.append(ways * power(total, MOD - 2) % MOD)
    return answers
