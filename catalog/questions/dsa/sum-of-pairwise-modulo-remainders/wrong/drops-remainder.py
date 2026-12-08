def pairwise_mod_sum(n: int) -> int:
    # Wrong on purpose: the leftover partial block of j values is left out.
    total = 0
    for i in range(1, n + 1):
        q = n // i
        total += i * (n - i) + (q - 1) * i * (i - 1) // 2
    return 2 * total % (10**9 + 7)
