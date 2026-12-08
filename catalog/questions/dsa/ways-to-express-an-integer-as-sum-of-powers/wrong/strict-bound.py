def number_of_ways(n, x):
    # Wrong on purpose: stops before a base whose power equals n exactly.
    MOD = 10**9 + 7
    ways = [0] * (n + 1)
    ways[0] = 1
    base = 1
    while base ** x < n:
        power = base ** x
        for total in range(n, power - 1, -1):
            ways[total] = (ways[total] + ways[total - power]) % MOD
        base += 1
    return ways[n]
