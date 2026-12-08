def circular_permutation(n: int, start: int) -> list[int]:
    # Wrong on purpose: the plain reflected code, which begins at 0 and ignores start.
    return [i ^ (i >> 1) for i in range(1 << n)]
