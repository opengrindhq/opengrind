def reconstruct_matrix(upper: int, lower: int, colsum: list[int]) -> list[list[int]]:
    # Wrong on purpose: fills the columns in order, so a column with a 1 can take a top 1 that a later 2 needs.
    n = len(colsum)
    top = [0] * n
    bottom = [0] * n
    for i in range(n):
        if colsum[i] == 2:
            top[i] = 1
            bottom[i] = 1
            upper -= 1
            lower -= 1
        elif colsum[i] == 1:
            if upper > 0:
                top[i] = 1
                upper -= 1
            else:
                bottom[i] = 1
                lower -= 1
    if upper != 0 or lower != 0:
        return []
    return [top, bottom]
