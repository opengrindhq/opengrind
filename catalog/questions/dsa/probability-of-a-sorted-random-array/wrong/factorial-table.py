def sorted_chances(n_values, m_values):
    # Wrong on purpose: the factorial table only goes up to 1000, but N + M - 1 can reach 1999.
    MOD = 1000000007
    LIMIT = 1000

    fact = [1] * (LIMIT + 1)
    for i in range(1, LIMIT + 1):
        fact[i] = fact[i - 1] * i % MOD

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
        ways = fact[n + m - 1] * power(fact[n], MOD - 2) % MOD * power(fact[m - 1], MOD - 2) % MOD
        total = power(m, n)
        answers.append(ways * power(total, MOD - 2) % MOD)
    return answers
