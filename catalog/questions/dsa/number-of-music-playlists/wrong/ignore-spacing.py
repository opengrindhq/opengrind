def num_music_playlists(n: int, goal: int, k: int) -> int:
    # Wrong on purpose: every used song may be replayed at once, so the replay rule is never applied.
    MOD = 10**9 + 7
    ways = [[0] * (n + 1) for _ in range(goal + 1)]
    ways[0][0] = 1
    for i in range(1, goal + 1):
        for j in range(1, min(i, n) + 1):
            fresh = ways[i - 1][j - 1] * (n - j + 1)
            replay = ways[i - 1][j] * j
            ways[i][j] = (fresh + replay) % MOD
    return ways[goal][n]
