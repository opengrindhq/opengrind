def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    # Wrong on purpose: makes every horizontal cut first, then every vertical cut, whatever their prices.
    # Each vertical cut then runs across all m rows.
    return sum(horizontal_cut) + m * sum(vertical_cut)
