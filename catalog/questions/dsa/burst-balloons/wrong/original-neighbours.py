from functools import lru_cache


def max_coins(nums: list[int]) -> int:
    # Wrong on purpose: a balloon's neighbours are taken from the original row, not from the row left at burst time.
    n = len(nums)

    @lru_cache(maxsize=None)
    def solve(lo: int, hi: int) -> int:
        if lo > hi:
            return 0
        top = 0
        for i in range(lo, hi + 1):
            left = nums[i - 1] if i > 0 else 1
            right = nums[i + 1] if i + 1 < n else 1
            top = max(top, left * nums[i] * right + solve(lo, i - 1) + solve(i + 1, hi))
        return top

    return solve(0, n - 1)
