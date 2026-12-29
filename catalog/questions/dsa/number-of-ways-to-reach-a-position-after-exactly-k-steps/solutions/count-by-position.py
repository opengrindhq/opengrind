def number_of_ways(start_pos, end_pos, k):
    MOD = 10**9 + 7
    # Column k is the start, so the columns cover every position k steps can reach.
    target = k + end_pos - start_pos
    if target < 0 or target > 2 * k:
        return 0
    ways = [[0] * (2 * k + 1) for _ in range(k + 1)]
    ways[0][k] = 1
    for taken in range(1, k + 1):
        before, now = ways[taken - 1], ways[taken]
        for spot in range(k - taken + 1, k + taken, 2):
            now[spot - 1] = (now[spot - 1] + before[spot]) % MOD
            now[spot + 1] = (now[spot + 1] + before[spot]) % MOD
    return ways[k][target]
