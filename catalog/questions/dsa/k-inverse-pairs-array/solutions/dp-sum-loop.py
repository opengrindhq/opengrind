def k_inverse_pairs(n: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[j] is how many arrangements of the numbers so far have j inverse pairs.
    # The number 1 alone has one arrangement, with no pairs.
    single = [1] + [0] * k
    ways = single
    for size in range(2, n + 1):
        old = ways
        ways = [0] * (k + 1)
        # The number `size` is the largest so far. It makes a pair with each number after it: 0 to `most` of them.
        most = size - 1
        for j in range(k + 1):
            low = max(0, j - most)
            total = 0
            for before in range(low, j + 1):
                total += old[before]
            ways[j] = total % MOD
    return ways[k]
