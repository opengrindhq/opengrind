def divide_truncated(x: int, y: int, n: int) -> str:
    # Wrong on purpose: rounds to n places instead of cutting off.
    return f'{x / y:.{n}f}'
