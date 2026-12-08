def num_music_playlists(n: int, goal: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[i][j]: playlists of i plays that use exactly j different songs.
    ways = [[0] * (n + 1) for _ in range(goal + 1)]
    ways[0][0] = 1
    for i in range(1, goal + 1):
        for j in range(1, min(i, n) + 1):
            fresh = ways[i - 1][j - 1] * (n - j + 1)
            replay = ways[i - 1][j] * max(j - k, 0)
            ways[i][j] = (fresh + replay) % MOD
    return ways[goal][n]
