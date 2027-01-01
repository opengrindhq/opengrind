def circular_game_losers(n: int, k: int) -> list[int]:
    # Wrong on purpose: plays n turns no matter what, so passes after the repeat still mark friends.
    received = [False] * n
    pos = 0
    received[pos] = True
    for turn in range(1, n + 1):
        places = turn * k
        pos = (pos + places) % n
        again = received[pos]  # seen, but never used to stop
        received[pos] = True
    return [i + 1 for i in range(n) if not received[i]]
