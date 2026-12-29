NONE = float("-inf")  # a pick that isn't possible


def max_score(points, m):
    n = len(points)
    cap = m + 1  # a cell needing more than m landings can never get them; capping keeps sums small
    top = max(points)

    def fits(target):
        # landings each cell needs: the target divided by its points, rounded up
        need = [min(cap, (target + p - 1) // p) for p in points]
        # what the straight walk leaves short: it lands once on a cell before the end, and twice from
        # the end on, except on the last cell, where it turns round
        short_before = [v - 1 if v > 1 else 0 for v in need]
        short_after = [v - 2 if v > 2 else 0 for v in need]
        short_after[n - 1] = short_before[n - 1]
        # the heaviest pick with no two neighbours, on cells i to n - 1, with cell i skipped or taken
        right_skip = [0] * (n + 1)
        right_take = [NONE] * (n + 1)
        for i in range(n - 1, -1, -1):
            right_skip[i] = max(right_skip[i + 1], right_take[i + 1])
            right_take[i] = short_after[i] + right_skip[i + 1]
        # the same for cells 0 to end - 1, with cell end - 1 skipped or taken
        left_skip, left_take = 0, NONE
        for end in range(n):
            straight = 2 * n - 1 - end
            # neighbours end - 1 and end are never both taken
            none_taken = left_skip + right_skip[end]
            left_taken = left_take + right_skip[end]
            right_taken = left_skip + right_take[end]
            bounces = max(none_taken, left_taken, right_taken)
            moves = straight + 2 * bounces
            if moves <= m:
                return True
            own = short_before[end]  # the cell at the end joins the left side
            left_skip, left_take = max(left_skip, left_take), left_skip + own
        return False

    lo, hi = 0, m * top // n + 1  # the lowest score never beats the average, so hi is out of reach
    while hi - lo > 1:
        mid = (lo + hi) // 2
        ok = fits(mid)
        if ok:
            lo = mid
        else:
            hi = mid
    return lo
