def max_score(points, m):
    n = len(points)
    if m < n:
        return 0  # too few moves to land on every cell

    def fits(target, end):
        # the straight walk: right to the last cell, then back to the end
        straight = 2 * n - 1 - end
        walk = [1 if i < end or i == n - 1 else 2 for i in range(n)]
        # landings each cell needs: the target divided by its points, rounded up
        need = [(target + p - 1) // p for p in points]
        lands = walk[:]
        bounces = 0
        for i in range(n):
            if lands[i] < need[i]:
                short = need[i] - lands[i]
                # every cell to the left is settled, so bounce with the right neighbour if there is one
                partner = i + 1 if i < n - 1 else i - 1
                lands[i] += short
                lands[partner] += short
                bounces += short
                moves = straight + 2 * bounces
                if moves > m:
                    return False
        return straight + 2 * bounces <= m

    best = min(points)  # walking straight across once already gives this
    while True:
        target = best + 1
        found = False
        for end in range(n - 1, -1, -1):
            if fits(target, end):
                found = True
                break
        if not found:
            return best
        best = target
