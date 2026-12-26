def star_triangle(n: int) -> list[str]:
    # Wrong on purpose: one string of 20 stars is stored once, and every row is cut from it.
    stars = '*' * 20
    return [stars[:i] for i in range(1, n + 1)]
