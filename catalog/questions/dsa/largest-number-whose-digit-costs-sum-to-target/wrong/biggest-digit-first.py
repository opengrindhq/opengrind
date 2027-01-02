def largest_number(cost: list[int], target: int) -> str:
    # Wrong on purpose: always paints the biggest digit that still fits in what is left.
    out = []
    left = target
    while True:
        fits = [digit for digit in range(9, 0, -1) if cost[digit - 1] <= left]
        if not fits:
            break
        d = fits[0]
        c = cost[d - 1]
        out.append(str(d))
        left -= c
        spent = target - left  # what the digits so far cost
    return "".join(out) if out else "0"
