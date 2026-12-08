def alternating_rings(n: int, m: int) -> list[list[str]]:
    # Wrong on purpose: the ring is measured from the top-left corner only.
    return [['X' if min(i, j) % 2 == 0 else '0' for j in range(m)] for i in range(n)]
