def count_segment_sets(n: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[drawn][last] = sets of `drawn` segments that use only points 0 to last.
    ways = [[0] * n for _ in range(k + 1)]
    for point in range(n):
        ways[0][point] = 1  # drawing nothing is one way
    for drawn in range(1, k + 1):
        ending = 0  # sets whose final segment ends exactly at last
        for last in range(1, n):
            ending = (ending + ways[drawn - 1][last - 1]) % MOD
            unused = ways[drawn][last - 1]  # sets where nothing ends at last
            ways[drawn][last] = (unused + ending) % MOD
    return ways[k][n - 1]
