def nth_root(n: int, m: int) -> int:
    # Wrong on purpose: trust the floating-point root and check only that one whole number.
    root = int(m ** (1 / n))
    return root if root ** n == m else -1
