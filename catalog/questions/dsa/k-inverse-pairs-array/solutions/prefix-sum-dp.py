def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[j] is how many arrangements of the numbers so far have j inverse pairs.
    # The number 1 alone has one arrangement, with no pairs.
    single = [1] + [0] * k
    ways = single
    for size in range(2, n + 1):
        old = ways
        # running[i] is the sum of the first i counts of the old row.
        running = [0] * (k + 2)
        for j in range(k + 1):
            running[j + 1] = running[j] + old[j]
        ways = [0] * (k + 1)
        # The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
        most = size - 1
        for j in range(k + 1):
            # So the arrangement without it had from `low` to j pairs.
            low = max(0, j - most)
            whole = running[j + 1]
            cut = running[low]
            ways[j] = (whole - cut) % MOD
    return ways[k]
