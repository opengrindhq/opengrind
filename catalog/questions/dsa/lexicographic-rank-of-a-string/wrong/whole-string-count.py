def lexicographic_rank(s: str) -> int:
    # Wrong on purpose: counts smaller letters in the whole string, including letters already used.
    n = len(s)
    fact = [1] * (n + 1)
    for k in range(1, n + 1):
        fact[k] = k * fact[k - 1]
    before = 0
    for i in range(n):
        letter = s[i]
        smaller = 0
        for c in s:
            if c < letter:
                smaller += 1
        orders = fact[n - 1 - i]
        added = smaller * orders
        before += added
    rank = before + 1
    return rank
