def good_indices(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    # dec[p]: length of the non-increasing run that ends at position p.
    dec = [1] * n
    for p in range(1, n):
        if nums[p - 1] >= nums[p]:
            dec[p] = dec[p - 1] + 1
    # inc[p]: length of the non-decreasing run that starts at position p.
    inc = [1] * n
    for p in range(n - 2, -1, -1):
        if nums[p] <= nums[p + 1]:
            inc[p] = inc[p + 1] + 1
    return [i for i in range(k, n - k) if dec[i - 1] >= k and inc[i + 1] >= k]
