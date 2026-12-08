def min_cover_sum(nums: list[int]) -> int:
    n = len(nums)

    def path(lo: int, hi: int, first_forced: bool, last_forced: bool) -> int:
        INF = 10 ** 9
        c = nums[lo]
        u = INF if first_forced else 0
        for i in range(lo + 1, hi + 1):
            c, u = min(c, u) + nums[i], c
        return c if last_forced else min(c, u)

    chosen = nums[0] + path(1, n - 1, False, False)
    skipped = path(1, n - 1, True, True)
    return min(chosen, skipped)
