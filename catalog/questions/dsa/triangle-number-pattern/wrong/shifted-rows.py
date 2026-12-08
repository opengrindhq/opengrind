def triangle_pattern(n: int) -> list[str]:
    # Wrong on purpose: the index counts from 0, so every row is one step off.
    return [str(i + 1) * i for i in range(n)]
