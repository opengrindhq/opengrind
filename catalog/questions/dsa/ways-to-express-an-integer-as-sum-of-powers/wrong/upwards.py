def number_of_ways(n, x):
    # Wrong on purpose: goes through the totals from small to large, so a base can be used again.
    MOD = 10**9 + 7
    ways = [0] * (n + 1)
    ways[0] = 1
    base = 1
    while base ** x <= n:
        power = base ** x
        for total in range(power, n + 1):
            rest = total - power
            skip = ways[total]
            take = ways[rest]  # on this walk, may already include this base
            ways[total] = (skip + take) % MOD
        base += 1
    return ways[n]
