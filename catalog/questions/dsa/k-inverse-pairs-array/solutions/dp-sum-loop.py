def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    ways = [0] * (k + 1)
    ways[0] = 1
    for size in range(2, n + 1):
        new = [0] * (k + 1)
        for j in range(k + 1):
            total = 0
            for t in range(min(j, size - 1) + 1):
                total += ways[j - t]
            new[j] = total % MOD
        ways = new
    return ways[k]
