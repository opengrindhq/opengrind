MOD = 10**9 + 7


def count_multisets(n: int, k: int) -> int:
    # ways[kinds][room]: purchases of at most room items from the first kinds kinds, buying nothing included.
    ways = [[1] * (k + 1) for _ in range(n + 1)]
    for kinds in range(1, n + 1):
        for room in range(1, k + 1):
            above = ways[kinds - 1][room]
            left = ways[kinds][room - 1]
            found = (above + left) % MOD
            ways[kinds][room] = found
    answer = (ways[n][k] - 1) % MOD
    return answer
