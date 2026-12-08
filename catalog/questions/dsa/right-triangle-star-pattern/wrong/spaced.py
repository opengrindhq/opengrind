def star_triangle(n: int) -> list[str]:
    # Wrong on purpose: the stars in each row are joined with spaces.
    return [' '.join('*' * i) for i in range(1, n + 1)]
