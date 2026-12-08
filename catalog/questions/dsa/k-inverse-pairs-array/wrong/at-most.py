def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    ways = [0] * (k + 1)
    ways[0] = 1
    for size in range(2, n + 1):
        running = [0] * (k + 2)
        for j in range(k + 1):
            running[j + 1] = running[j] + ways[j]
        ways = [(running[j + 1] - running[max(0, j - (size - 1))]) % MOD for j in range(k + 1)]
    # Mistake: adds up every count up to k, which counts arrangements with at most k pairs.
    return sum(ways) % MOD
