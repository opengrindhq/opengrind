def flower_game(n, m):
    # Ana takes the last flower exactly when x + y is odd: odd x with even y, or even x with odd y.
    odd_x, even_x = (n + 1) // 2, n // 2
    odd_y, even_y = (m + 1) // 2, m // 2
    return odd_x * even_y + even_x * odd_y
