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
        first = end - 1  # where the shortest complete stretch from start ends; every later end works too
        works = len(nums) - first
        total += works
        leaving = nums[start]
        counts[leaving] -= 1
        if counts[leaving] == 0:
            del counts[leaving]
    return total
