def num_music_playlists(n: int, goal: int, k: int) -> int:
    MOD = 10**9 + 7
    # ways[i][j]: playlists of i plays that use exactly j different songs.
    ways = [[0] * (n + 1) for _ in range(goal + 1)]
    ways[0][0] = 1
    for i in range(1, goal + 1):
        for j in range(1, min(i, n) + 1):
            # The last play is a song's first play: j - 1 songs were used before it.
            fewer = ways[i - 1][j - 1]
            unused = n - (j - 1)
            fresh = fewer * unused
            # Or a replay: the same j songs were used, and the k latest are too recent.
            same = ways[i - 1][j]
            allowed = max(j - k, 0)
            replay = same * allowed
            total = (fresh + replay) % MOD
            ways[i][j] = total
    return ways[goal][n]
