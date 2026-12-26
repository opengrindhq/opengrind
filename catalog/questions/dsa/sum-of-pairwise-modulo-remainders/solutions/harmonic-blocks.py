def pairwise_mod_sum(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        q, r = divmod(n, i)
        smaller = i * (n - i)  # i mod j is i for every j above i
        blocks = (q - 1) * i * (i - 1) // 2  # full blocks of j mod i: 0 to i - 1 each
        leftover = r * (r + 1) // 2  # the leftover of j mod i: 0 to r
        total += smaller + blocks + leftover
    return 2 * total % (10**9 + 7)
