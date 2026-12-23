def search_range(nums: list[int], target: int) -> list[int]:
    def first_at_least(x: int) -> int:
        lo, hi = 0, len(nums)
        while lo < hi:
            mid = (lo + hi) // 2
            value = nums[mid]
            if value < x:
                lo = mid + 1  # mid and everything before it are below x
            else:
                hi = mid  # mid and everything after it are at least x
        return lo

    start = first_at_least(target)
    if start == len(nums) or nums[start] != target:
        return [-1, -1]
    end = first_at_least(target + 1) - 1
    return [start, end]
