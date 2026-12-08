def circular_game_losers(n: int, k: int) -> list[int]:
    # Wrong on purpose: plays n turns no matter what, so passes after the repeat still mark friends.
    received = [False] * n
    pos = 0
    received[pos] = True
    for turn in range(1, n + 1):
        pos = (pos + turn * k) % n
        received[pos] = True
    return [i + 1 for i in range(n) if not received[i]]
