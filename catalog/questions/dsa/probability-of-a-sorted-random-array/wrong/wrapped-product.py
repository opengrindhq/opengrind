def sorted_chances(n_values, m_values):
    # Wrong on purpose: the running numerator is kept as a signed 64-bit integer and only reduced at the end.
    MOD = 1000000007

    def wrap(x):
        x &= (1 << 64) - 1
        return x - (1 << 64) if x >= (1 << 63) else x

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
        num = 1
        den = 1
        for i in range(1, n + 1):
            num = wrap(num * (m - 1 + i))
            den = den * i % MOD
        ways = (num % MOD) * power(den, MOD - 2) % MOD
        total = power(m, n)
        answers.append(ways * power(total, MOD - 2) % MOD)
    return answers
