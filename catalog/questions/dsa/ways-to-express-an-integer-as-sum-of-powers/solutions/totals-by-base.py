MOD = 10**9 + 7


def number_of_ways(n, x):
    ways = [0] * (n + 1)
    ways[0] = 1  # the empty set makes 0
    base = 1
    while base ** x <= n:
        power = base ** x
        # Going down from the top total means each base is added at most once to any total.
        for total in range(n, power - 1, -1):
            rest = total - power
            skip = ways[total]  # the sets without this base
            take = ways[rest]  # the sets with it
            ways[total] = (skip + take) % MOD
        base += 1
    return ways[n]
