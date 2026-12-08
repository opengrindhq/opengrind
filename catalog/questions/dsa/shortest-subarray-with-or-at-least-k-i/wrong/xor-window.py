def minimum_subarray_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: takes an element back out of the running OR with XOR, as if OR could be undone.
    best = -1
    left = 0
    value = 0
    for right in range(len(nums)):
        value |= nums[right]
        while value >= k and left <= right:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
            value ^= nums[left]
            left += 1
    return best
