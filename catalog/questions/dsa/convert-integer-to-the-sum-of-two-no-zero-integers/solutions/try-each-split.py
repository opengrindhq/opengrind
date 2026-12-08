def get_no_zero_integers(n: int) -> list[int]:
    for a in range(1, n):
        b = n - a
        if "0" not in str(a) and "0" not in str(b):
            return [a, b]
    # Unreachable for the constraints: every n in range has a zero-free split.
    return [0, 0]
