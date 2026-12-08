def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    horizontal = sorted(horizontal_cut, reverse=True)
    vertical = sorted(vertical_cut, reverse=True)
    h_strips = 1  # horizontal strips the cake is in so far
    v_strips = 1  # vertical strips the cake is in so far
    i = j = 0
    total = 0
    while i < len(horizontal) or j < len(vertical):
        if j == len(vertical) or (i < len(horizontal) and horizontal[i] >= vertical[j]):
            # A horizontal cut runs across every vertical strip.
            total += horizontal[i] * v_strips
            h_strips += 1
            i += 1
        else:
            # A vertical cut runs across every horizontal strip.
            total += vertical[j] * h_strips
            v_strips += 1
            j += 1
    return total
