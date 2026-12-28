def lexicographic_rank(s: str) -> int:
    n = len(s)
    fact = [1] * (n + 1)  # fact[k]: how many ways k letters can be ordered
    for k in range(1, n + 1):
        fewer = fact[k - 1]
        fact[k] = k * fewer  # any of the k letters first, then the others in any order
    before = 0
    for i in range(n):
        letter = s[i]
        smaller = 0
        for j in range(i + 1, n):
            if s[j] < letter:
                smaller += 1
        orders = fact[n - 1 - i]
        added = smaller * orders  # each smaller letter here, then the rest in any order
        before += added
    return before + 1
