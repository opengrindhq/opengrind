def min_time(skill: list[int], mana: list[int]) -> int:
    n = len(skill)
    prefix = [0] * (n + 1)
    for i, s in enumerate(skill):
        prefix[i + 1] = prefix[i] + s
    # Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
    hull = []
    for i in range(n):
        x, y = prefix[i], prefix[i + 1]
        while len(hull) >= 2:
            (ox, oy), (ax, ay) = hull[-2], hull[-1]
            if (ax - ox) * (y - oy) - (ay - oy) * (x - ox) < 0:
                break
            hull.pop()
        hull.append((x, y))
    total = 0
    for j in range(len(mana) - 1):
        a, b = mana[j], mana[j + 1]
        # Along the hull, a * y - b * x rises while the next edge is steeper than b / a, then falls.
        lo, hi = 0, len(hull) - 1
        while lo < hi:
            mid = (lo + hi) // 2
            (x0, y0), (x1, y1) = hull[mid], hull[mid + 1]
            if a * (y1 - y0) <= b * (x1 - x0):
                hi = mid
            else:
                lo = mid + 1
        x, y = hull[lo]
        total += a * y - b * x
    return total + prefix[n] * mana[-1]
