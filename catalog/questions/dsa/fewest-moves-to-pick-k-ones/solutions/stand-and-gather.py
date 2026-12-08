from bisect import bisect_left, bisect_right


def min_moves(nums: list[int], k: int, max_changes: int) -> int:
    n = len(nums)
    ones = [i for i in range(n) if nums[i] == 1]
    zeros = [i for i in range(n) if nums[i] == 0]
    q = len(ones)
    prefix = [0]
    for p in ones:
        prefix.append(prefix[-1] + p)
    INF = float("inf")
    best = INF
    for a in range(n):
        s = bisect_left(ones, a)
        is_one = s < q and ones[s] == a
        r = bisect_right(ones, a)
        # dn: distance to the nearest one other than a's own. dz: distance to the nearest zero cell other than a.
        dn = INF
        if s > 0:
            dn = a - ones[s - 1]
        if r < q:
            dn = min(dn, ones[r] - a)
        z = bisect_left(zeros, a)
        dz = INF
        if z > 0:
            dz = a - zeros[z - 1]
        z2 = bisect_right(zeros, a)
        if z2 < len(zeros):
            dz = min(dz, zeros[z2] - a)

        def nearest_sum(t):
            # Total distance of the t ones nearest to a: some from the left of a, the rest from the right.
            lo, hi = max(0, t - (q - s)), min(t, s)
            while lo < hi:
                mid = (lo + hi) // 2
                if a - ones[s - mid - 1] >= ones[s + t - mid - 1] - a:
                    hi = mid
                else:
                    lo = mid + 1
            left = lo
            right = t - left
            return a * left - (prefix[s] - prefix[s - left]) + (prefix[s + right] - prefix[s]) - a * right

        def solve(c, jlo, jhi):
            # Take t existing ones, nearest first, and k - t creations that cost c each; t is in [jlo, jhi].
            if jlo > jhi:
                return INF
            cnt = bisect_right(ones, a + c) - bisect_left(ones, a - c)
            t = min(max(cnt, jlo), jhi)
            return nearest_sum(t) + (k - t) * c

        if q >= k:
            best = min(best, nearest_sum(k))
        if dz < INF:
            best = min(best, solve(1 + dz, max(0, k - max_changes), min(k, q)))
        if dn < dz:
            # A creation can reuse the spot of the nearest other one only after that one has been taken.
            thr = 2 if is_one else 1
            best = min(best, solve(1 + dn, max(thr, k - max_changes), min(k, q)))
    return best
