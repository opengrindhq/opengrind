def count_partitions(s: str) -> int:
    MOD = 10**9 + 7
    n = len(s)
    # ways[d][i]: cuts of the first i characters where every piece has exactly d distinct characters.
    ways = [[0] * (n + 1) for _ in range(27)]
    for d in range(1, 27):
        ways[d][0] = 1
    for i in range(1, n + 1):
        seen = [False] * 26
        distinct = 0
        # Walk the start of the last piece leftwards, so its distinct count grows one step at a time.
        for j in range(i - 1, -1, -1):
            c = ord(s[j]) - ord('a')
            if not seen[c]:
                seen[c] = True
                distinct += 1
            before = ways[distinct][j]
            ways[distinct][i] = (ways[distinct][i] + before) % MOD
    total = 0
    for d in range(1, 27):
        total = (total + ways[d][n]) % MOD
    return total
