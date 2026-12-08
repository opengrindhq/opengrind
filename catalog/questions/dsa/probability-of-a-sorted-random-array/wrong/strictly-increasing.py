def sorted_chances(n_values, m_values):
    # Wrong on purpose: counts strictly increasing arrays, C(M, N), so repeated values are never allowed.
    MOD = 1000000007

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
        ways = 1
        for i in range(1, n + 1):
            ways = ways * (m - i + 1) % MOD * power(i, MOD - 2) % MOD
        total = power(m, n)
        answers.append(ways * power(total, MOD - 2) % MOD)
    return answers
