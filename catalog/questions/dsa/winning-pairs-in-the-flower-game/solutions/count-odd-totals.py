def flower_game(n, m):
    # Ana wins exactly when x + y is odd: odd x with even y, or even x with odd y.
    return ((n + 1) // 2) * (m // 2) + (n // 2) * ((m + 1) // 2)
