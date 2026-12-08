def pairwise_mod_sum(n: int) -> int:
    total = 0
    for i in range(1, n + 1):
        for j in range(1, n + 1):
            total += i % j + j % i
    return total % (10**9 + 7)
