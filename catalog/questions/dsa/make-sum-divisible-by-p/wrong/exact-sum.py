def min_subarray(nums: list[int], p: int) -> int:
    # Wrong on purpose: slides a window for a run whose sum is exactly the remainder, not just one with that remainder.
    n = len(nums)
    target = sum(nums) % p
    if target == 0:
        return 0
    best = -1
    left = 0
    window = 0
    for right in range(n):
        window += nums[right]
        while window > target and left <= right:
            window -= nums[left]
            left += 1
        if window == target and right - left + 1 < n:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
    return best
