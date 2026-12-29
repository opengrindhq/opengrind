def largest_subarray(nums: list[int], k: int) -> list[int]:
    last = len(nums) - k  # the last start with room for k numbers
    best = nums[:k]
    for start in range(1, last + 1):
        window = nums[start:start + k]
        if window > best:  # lists compare spot by spot, from the first
            best = window
    return best
