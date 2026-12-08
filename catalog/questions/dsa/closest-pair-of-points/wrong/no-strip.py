def closest_pair(points: list[list[int]]) -> int:
    # Wrong on purpose: divides by x and never checks a pair that crosses the dividing line.
    pts = sorted(points)

    def solve(lo, hi):
        if hi - lo <= 3:
            return min((pts[i][0] - pts[j][0]) ** 2 + (pts[i][1] - pts[j][1]) ** 2 for i in range(lo, hi) for j in range(i + 1, hi))
        mid = (lo + hi) // 2
        return min(solve(lo, mid), solve(mid, hi))

    return solve(0, len(pts))
