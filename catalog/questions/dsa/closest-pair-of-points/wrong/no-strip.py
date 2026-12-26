def closest_pair(points: list[list[int]]) -> int:
    # Wrong on purpose: cuts the points in half by x and never checks a pair that crosses the cut line.
    pts = sorted(points)

    def solve(lo, hi):
        if hi - lo <= 3:
            return min((pts[i][0] - pts[j][0]) ** 2 + (pts[i][1] - pts[j][1]) ** 2 for i in range(lo, hi) for j in range(i + 1, hi))
        mid = (lo + hi) // 2
        mid_x = pts[mid][0]
        best_left = solve(lo, mid)
        best_right = solve(mid, hi)
        return min(best_left, best_right)

    return solve(0, len(pts))
