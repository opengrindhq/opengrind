def square_pattern(n: int) -> str:
    row = str(n) * n
    return "\n".join([row] * n)
