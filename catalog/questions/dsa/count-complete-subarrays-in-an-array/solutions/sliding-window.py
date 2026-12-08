def count_complete_subarrays(nums: list[int]) -> int:
    need = len(set(nums))
    counts = {}  # how often each value appears in the window nums[start:end]
    end = 0
    total = 0
    for start in range(len(nums)):
        while end < len(nums) and len(counts) < need:
            counts[nums[end]] = counts.get(nums[end], 0) + 1
            end += 1
        if len(counts) < need:
            break
        # The window is the shortest complete stretch from start, so every end from its last position on also counts.
        total += len(nums) - end + 1
        leaving = nums[start]
        counts[leaving] -= 1
        if counts[leaving] == 0:
            del counts[leaving]
    return total
