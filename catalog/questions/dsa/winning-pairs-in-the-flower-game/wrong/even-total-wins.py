def flower_game(n, m):
    # Wrong: treats an even total as Ana's win, as if Ben took the last flower.
    return ((n + 1) // 2) * ((m + 1) // 2) + (n // 2) * (m // 2)
