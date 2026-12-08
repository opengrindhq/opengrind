def star_triangle(n: int) -> list[str]:
    # Wrong on purpose: the loop stops one row early, so the last row is missing.
    return ['*' * i for i in range(1, n)]
