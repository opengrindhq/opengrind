def missing_element(nums: list[int], k: int) -> int:
    # Find the first position with at least k missing numbers on the way to it.
    lo, hi = 0, len(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        # From nums[0] up to value there are value - nums[0] steps, and mid of them land on list values.
        value = nums[mid]
        missing = value - nums[0] - mid
        if missing >= k:
            hi = mid
        else:
            lo = mid + 1
    # Above nums[0] and up to the answer there are k missing numbers and passed list values.
    passed = lo - 1
    answer = nums[0] + k + passed
    return answer
