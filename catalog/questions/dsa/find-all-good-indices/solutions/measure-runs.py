def good_indices(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    # dec[p]: length of the non-increasing run that ends at position p.
    dec = [1] * n
    for p in range(1, n):
        q = p - 1
        if nums[q] >= nums[p]:
            dec[p] = dec[q] + 1
    # inc[p]: length of the non-decreasing run that starts at position p.
    inc = [1] * n
    for p in range(n - 2, -1, -1):
        q = p + 1
        if nums[p] <= nums[q]:
            inc[p] = inc[q] + 1
    out = []
    for i in range(k, n - k):
        before = dec[i - 1]
        after = inc[i + 1]
        if before >= k and after >= k:
            out.append(i)
    return out
