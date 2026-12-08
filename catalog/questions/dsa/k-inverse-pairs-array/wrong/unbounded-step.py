def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    ways = [0] * (k + 1)
    ways[0] = 1
    for size in range(2, n + 1):
        running = [0] * (k + 2)
        for j in range(k + 1):
            running[j + 1] = running[j] + ways[j]
        # Mistake: the window starts at zero, so it ignores that the new number adds at most size - 1 pairs.
        ways = [running[j + 1] % MOD for j in range(k + 1)]
    return ways[k]
