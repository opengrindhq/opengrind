def get_skyline(buildings: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: once a building has started, it is never forgotten.
    best = 0
    out = []
    for left, right, height in buildings:
        best = max(best, height)
        if not out or out[-1][1] != best:
            out.append([left, best])
    out.append([max(right for _, right, _ in buildings), 0])
    return out
