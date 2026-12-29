def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    horizontal = sorted(horizontal_cut, reverse=True)
    vertical = sorted(vertical_cut, reverse=True)
    h_strips = 1  # horizontal strips the cake is in so far
    v_strips = 1  # vertical strips the cake is in so far
    i = j = 0
    total = 0
    while i < len(horizontal) or j < len(vertical):
        if j == len(vertical) or (i < len(horizontal) and horizontal[i] >= vertical[j]):
            # A horizontal line is cut once in every vertical strip.
            price, pieces = horizontal[i], v_strips
            h_strips += 1
            i += 1
        else:
            # A vertical line is cut once in every horizontal strip.
            price, pieces = vertical[j], h_strips
            v_strips += 1
            j += 1
        cost = price * pieces
        total += cost
    return total
