def find_radius(houses: list[int], heaters: list[int]) -> int:
    ordered = sorted(heaters)
    m = len(ordered)
    radius = 0
    for house in houses:
        # Find the first heater at or past this house. lo ends at m when there is none.
        lo, hi = 0, m
        while lo < hi:
            mid = (lo + hi) // 2
            if ordered[mid] >= house:
                hi = mid
            else:
                lo = mid + 1
        # A side with no heater counts as endlessly far away.
        left = ordered[lo - 1] if lo > 0 else float("-inf")
        right = ordered[lo] if lo < m else float("inf")
        left_gap = house - left
        right_gap = right - house
        nearest = min(left_gap, right_gap)
        radius = max(radius, nearest)
    return radius
