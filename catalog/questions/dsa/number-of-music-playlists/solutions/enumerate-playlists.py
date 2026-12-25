def num_music_playlists(n: int, goal: int, k: int) -> int:
    count = 0

    def extend(history: list) -> None:
        nonlocal count
        if len(history) == goal:
            used = len(set(history))
            if used == n:
                count += 1
            return
        for song in range(1, n + 1):
            if song in history:
                last = max(i for i, s in enumerate(history) if s == song)
                others = len(set(history[last + 1:]))
                if others < k:
                    continue
            extend(history + [song])

    extend([])
    return count % (10**9 + 7)
