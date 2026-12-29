def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    # Wrong on purpose: makes every horizontal cut first, then every vertical cut, whatever their prices.
    # Each vertical line is then cut in all m rows.
    lines = horizontal_cut + vertical_cut
    total = 0
    for k in range(len(lines)):
        price = lines[k]
        pieces = 1 if k < len(horizontal_cut) else m
        cost = price * pieces
        total += cost
    return total
