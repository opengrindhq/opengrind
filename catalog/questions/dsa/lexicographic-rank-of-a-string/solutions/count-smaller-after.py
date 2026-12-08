def lexicographic_rank(s: str) -> int:
    n = len(s)
    fact = [1] * (n + 1)
    for k in range(1, n + 1):
        fact[k] = fact[k - 1] * k
    rank = 0
    for i in range(n):
        smaller = sum(1 for c in s[i + 1:] if c < s[i])
        rank += smaller * fact[n - 1 - i]
    return rank + 1
