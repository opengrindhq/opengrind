def good_indices(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    # dec[end]: length of the non-increasing run that ends at position end.
    dec = [1] * n
    for end in range(1, n):
        prev = end - 1
        if nums[prev] >= nums[end]:
            dec[end] = dec[prev] + 1
    # inc[start]: length of the non-decreasing run that starts at position start.
    inc = [1] * n
    for start in range(n - 2, -1, -1):
        nxt = start + 1
        if nums[start] <= nums[nxt]:
            inc[start] = inc[nxt] + 1
    out = []
    for i in range(k, n - k):
        before = dec[i - 1]
        after = inc[i + 1]
        if before >= k and after >= k:
            out.append(i)
    return out
