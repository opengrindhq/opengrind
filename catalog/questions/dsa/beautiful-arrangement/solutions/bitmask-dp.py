def count_arrangement(n):
    # ways[mask]: how many ways to fill the first positions with exactly the numbers in mask.
    # Bit v - 1 of mask is set when number v is already placed.
    ways = [0] * (1 << n)
    ways[0] = 1
    for mask in range(1 << n):
        if ways[mask] == 0:
            continue
        pos = bin(mask).count("1") + 1  # the next position to fill
        if pos > n:
            continue
        for v in range(1, n + 1):
            bit = 1 << (v - 1)
            if not mask & bit and (v % pos == 0 or pos % v == 0):
                ways[mask | bit] += ways[mask]
    return ways[(1 << n) - 1]
