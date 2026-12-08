def num_music_playlists(n: int, goal: int, k: int) -> int:
    # Wrong on purpose: asks for one more distinct song than the rule does before a replay.
    MOD = 10**9 + 7
    ways = [[0] * (n + 1) for _ in range(goal + 1)]
    ways[0][0] = 1
    for i in range(1, goal + 1):
        for j in range(1, min(i, n) + 1):
            fresh = ways[i - 1][j - 1] * (n - j + 1)
            replay = ways[i - 1][j] * max(j - k - 1, 0)
            ways[i][j] = (fresh + replay) % MOD
    return ways[goal][n]
