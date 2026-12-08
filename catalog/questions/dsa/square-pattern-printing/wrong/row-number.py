def square_pattern(n: int) -> str:
    # Wrong on purpose: writes the row number instead of n.
    return "\n".join(str(i + 1) * n for i in range(n))
