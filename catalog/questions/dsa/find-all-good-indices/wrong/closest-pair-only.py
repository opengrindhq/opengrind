def good_indices(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: only the pair of values nearest the index is compared on each side.
    n = len(nums)
    good = []
    for i in range(k, n - k):
        left_ok = k < 2 or nums[i - 2] >= nums[i - 1]
        right_ok = k < 2 or nums[i + 1] <= nums[i + 2]
        if left_ok and right_ok:
            good.append(i)
    return good
