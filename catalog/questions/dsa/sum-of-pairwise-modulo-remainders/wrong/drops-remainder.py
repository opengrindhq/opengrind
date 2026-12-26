def pairwise_mod_sum(n: int) -> int:
    # Wrong on purpose: the leftover, the remainders 0 to r, is never added.
    total = 0
    for i in range(1, n + 1):
        q, r = divmod(n, i)
        smaller = i * (n - i)
        blocks = (q - 1) * i * (i - 1) // 2
        total += smaller + blocks
    return 2 * total % (10**9 + 7)
