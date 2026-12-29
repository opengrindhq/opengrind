def max_building(n: int, restrictions: list[list[int]]) -> int:
    # Building 1 is fixed at height 0, so it joins the limits as well.
    limits = [[1, 0]] + restrictions
    best = 0
    for i in range(1, n + 1):
        # Walking away from a limited building, the row can climb by at most 1 at each step.
        allowed = [limit + abs(i - building) for building, limit in limits]
        height = min(allowed)
        best = max(best, height)
    return best
