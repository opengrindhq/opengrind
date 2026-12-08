def largest_number(cost: list[int], target: int) -> str:
    # Wrong on purpose: always takes the biggest digit that still fits in what is left.
    out = []
    left = target
    while True:
        fits = [d for d in range(9, 0, -1) if cost[d - 1] <= left]
        if not fits:
            break
        out.append(str(fits[0]))
        left -= cost[fits[0] - 1]
    return "".join(out) if out else "0"
