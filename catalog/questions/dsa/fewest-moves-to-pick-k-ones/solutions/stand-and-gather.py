from bisect import bisect_left, bisect_right
from itertools import accumulate


def min_moves(nums: list[int], k: int, max_changes: int) -> int:
    n = len(nums)
    ones = [i for i in range(n) if nums[i] == 1]
    zeros = [i for i in range(n) if nums[i] == 0]
    q = len(ones)
    prefix = list(accumulate(ones, initial=0))
    INF = float("inf")

    def nearest_sum(a, s, t):
        # Total distance of the t ones nearest to a: some from the left of a, the rest from the right.
        lo, hi = max(0, t - (q - s)), min(t, s)
        while lo < hi:
            mid = (lo + hi) // 2
            if a - ones[s - mid - 1] >= ones[s + t - mid - 1] - a:
                hi = mid
            else:
                lo = mid + 1
        left, right = lo, t - lo
        left_sum, right_sum = prefix[s] - prefix[s - left], prefix[s + right] - prefix[s]
        left_moves, right_moves = a * left - left_sum, right_sum - a * right
        return left_moves + right_moves

    def solve(a, b, c, jlo, jhi):
        # Take t existing ones, nearest first, and created = k - t creations that cost c each; t is in [jlo, jhi].
        if c == INF or jlo > jhi:
            return INF
        cnt = bisect_right(ones, a + c) - bisect_left(ones, a - c)
        t = min(max(cnt, jlo), jhi)
        slides = nearest_sum(a, b, t)
        created = k - t
        total = slides + created * c
        return total

    best = INF
    for a in range(n):
        # b and z: how many ones and zero cells lie before a. r and z2 count a itself too.
        b, r = bisect_left(ones, a), bisect_right(ones, a)
        z, z2 = bisect_left(zeros, a), bisect_right(zeros, a)
        # dn: distance to the nearest one other than a's own. dz: distance to the nearest zero cell other than a.
        dn = min(a - ones[b - 1] if b > 0 else INF, ones[r] - a if r < q else INF)
        dz = min(a - zeros[z - 1] if z > 0 else INF, zeros[z2] - a if z2 < len(zeros) else INF)
        if q >= k:
            best = min(best, nearest_sum(a, b, k))
        best = min(best, solve(a, b, 1 + dz, max(0, k - max_changes), min(k, q)))
        if dn < dz:
            # A creation can reuse the spot of the nearest other one only after that one has been taken.
            thr = 2 if r > b else 1
            best = min(best, solve(a, b, 1 + dn, max(thr, k - max_changes), min(k, q)))
    return best
