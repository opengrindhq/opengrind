def shortest_subarray(nums: list[int], k: int) -> int:
    # Wrong on purpose: a sliding window that grows to reach k and then shrinks from the left.
    best = -1
    left = 0
    total = 0
    for right, x in enumerate(nums):
        total += x
        while total >= k:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
            total -= nums[left]
            left += 1
    return best
