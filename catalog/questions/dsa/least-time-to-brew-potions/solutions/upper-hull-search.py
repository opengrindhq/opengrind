def upper_hull(points: list[tuple[int, int]]) -> list[tuple[int, int]]:
    hull = []
    for p in points:
        while len(hull) >= 2:
            prev, last = hull[-2], hull[-1]
            # Below 0: last is above the straight line from prev to p, so it stays.
            turn = (last[0] - prev[0]) * (p[1] - prev[1]) - (last[1] - prev[1]) * (p[0] - prev[0])
            if turn < 0:
                break
            hull.pop()
        hull.append(p)
    return hull


def min_time(skill: list[int], mana: list[int]) -> int:
    n = len(skill)
    prefix = [0] * (n + 1)
    for i, s in enumerate(skill):
        prefix[i + 1] = prefix[i] + s
    # Wizard i is the point (prefix[i], prefix[i + 1]). Only points on the upper hull can give the largest gap.
    hull = upper_hull([(prefix[i], prefix[i + 1]) for i in range(n)])
    total = 0
    for j in range(len(mana) - 1):
        a, b = mana[j], mana[j + 1]
        # Along the hull, a * y - b * x rises while a step gains more than it costs, then falls.
        lo, hi = 0, len(hull) - 1
        while lo < hi:
            mid = (lo + hi) // 2
            gain = a * (hull[mid + 1][1] - hull[mid][1])
            cost = b * (hull[mid + 1][0] - hull[mid][0])
            if gain <= cost:
                hi = mid
            else:
                lo = mid + 1
        gap = a * hull[lo][1] - b * hull[lo][0]
        total += gap
    last_potion = prefix[n] * mana[-1]
    return total + last_potion
