def lexicographic_rank(s: str) -> int:
    # Wrong on purpose: counts smaller letters in the whole string, including letters already used.
    n = len(s)
    fact = [1] * (n + 1)
    for k in range(1, n + 1):
        fact[k] = fact[k - 1] * k
    rank = 0
    for i in range(n):
        smaller = sum(1 for c in s if c < s[i])
        rank += smaller * fact[n - 1 - i]
    return rank + 1
