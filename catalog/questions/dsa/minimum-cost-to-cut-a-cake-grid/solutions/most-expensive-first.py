def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    horizontal = sorted(horizontal_cut, reverse=True)
    vertical = sorted(vertical_cut, reverse=True)
    i = j = 0
    rows = cols = 1  # pieces across the cake so far, counted as rows and as column strips
    total = 0
    while i < len(horizontal) or j < len(vertical):
        if j == len(vertical) or (i < len(horizontal) and horizontal[i] >= vertical[j]):
            # A horizontal cut runs through every column strip.
            total += horizontal[i] * cols
            rows += 1
            i += 1
        else:
            # A vertical cut runs through every row.
            total += vertical[j] * rows
            cols += 1
            j += 1
    return total
