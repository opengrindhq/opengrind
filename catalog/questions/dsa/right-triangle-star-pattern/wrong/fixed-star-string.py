def star_triangle(n: int) -> list[str]:
    # Wrong on purpose: one string of 20 stars is built once, and each row takes a prefix of it.
    stars = '*' * 20
    return [stars[:i] for i in range(1, n + 1)]
