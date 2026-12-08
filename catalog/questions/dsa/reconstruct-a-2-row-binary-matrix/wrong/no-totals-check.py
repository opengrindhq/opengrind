def reconstruct_matrix(upper: int, lower: int, colsum: list[int]) -> list[list[int]]:
    # Wrong on purpose: fills the two rows but never checks that the totals are used up.
    n = len(colsum)
    top = [0] * n
    bottom = [0] * n
    for i, c in enumerate(colsum):
        if c == 2:
            top[i] = 1
            bottom[i] = 1
            upper -= 1
            lower -= 1
    for i, c in enumerate(colsum):
        if c == 1:
            if upper > 0:
                top[i] = 1
                upper -= 1
            else:
                bottom[i] = 1
                lower -= 1
    return [top, bottom]
