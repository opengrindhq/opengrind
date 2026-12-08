def beautiful_array(n: int) -> list[int]:
    # Wrong on purpose: every odd number in order, then every even number in order, with no split inside the odd block.
    return list(range(1, n + 1, 2)) + list(range(2, n + 1, 2))
