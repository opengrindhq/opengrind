def pairwise_mod_sum(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        q, r = divmod(n, i)
        total += i * (n - i) + (q - 1) * i * (i - 1) // 2 + r * (r + 1) // 2
    return 2 * total % (10**9 + 7)
