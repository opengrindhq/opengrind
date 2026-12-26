def missing_element(nums: list[int], k: int) -> int:
    # Wrong on purpose: hi starts on the last position, so lo can never move past the last value.
    lo, hi = 0, len(nums) - 1
    while lo < hi:
        mid = (lo + hi) // 2
        value = nums[mid]
        missing = value - nums[0] - mid
        if missing >= k:
            hi = mid
        else:
            lo = mid + 1
    passed = lo - 1
    answer = nums[0] + k + passed
    return answer
