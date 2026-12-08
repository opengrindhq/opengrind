def minimum_cost(m: int, n: int, horizontal_cut: list[int], vertical_cut: list[int]) -> int:
    # Wrong on purpose: makes the cheapest cuts first, with the same charging rule.
    cuts = sorted([(cost, "h") for cost in horizontal_cut] + [(cost, "v") for cost in vertical_cut])
    rows = cols = 1
    total = 0
    for cost, kind in cuts:
        if kind == "h":
            total += cost * cols
            rows += 1
        else:
            total += cost * rows
            cols += 1
    return total
