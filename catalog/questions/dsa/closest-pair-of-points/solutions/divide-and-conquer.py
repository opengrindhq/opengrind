from operator import itemgetter


def closest_pair(points: list[list[int]]) -> int:
    pts = sorted((x, y) for x, y in points)
    by_y = itemgetter(1)

    def dist(p, q):
        return (p[0] - q[0]) ** 2 + (p[1] - q[1]) ** 2

    def solve(lo, hi):
        # Returns the best squared distance among pts[lo:hi], and those points sorted by y.
        if hi - lo <= 3:
            best = min(dist(pts[i], pts[j]) for i in range(lo, hi) for j in range(i + 1, hi))
            return best, sorted(pts[lo:hi], key=by_y)
        mid = (lo + hi) // 2
        mid_x = pts[mid][0]
        best_left, left = solve(lo, mid)
        best_right, right = solve(mid, hi)
        best = min(best_left, best_right)
        merged = sorted(left + right, key=by_y)
        strip = [p for p in merged if (p[0] - mid_x) ** 2 < best]
        for i in range(len(strip)):
            j = i + 1
            while j < len(strip) and (strip[j][1] - strip[i][1]) ** 2 < best:
                best = min(best, dist(strip[i], strip[j]))
                j += 1
        return best, merged

    return solve(0, len(pts))[0]
