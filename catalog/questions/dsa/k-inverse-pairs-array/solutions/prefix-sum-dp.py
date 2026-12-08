def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[j] for the arrangements of the numbers so far, with j inverse pairs.
    ways = [0] * (k + 1)
    ways[0] = 1
    for size in range(2, n + 1):
        # Adding the number `size` at the end creates t inverse pairs, for t from 0 to size - 1.
        # So the new count for j is the sum of the old counts from j - (size - 1) up to j.
        running = [0] * (k + 2)
        for j in range(k + 1):
            running[j + 1] = running[j] + ways[j]
        ways = [(running[j + 1] - running[max(0, j - (size - 1))]) % MOD for j in range(k + 1)]
    return ways[k]
