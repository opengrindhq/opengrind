def find_max_average(nums: list[int], k: int) -> float:
    best = None
    for start in range(len(nums) - k + 1):
        total = sum(nums[start:start + k])
        if best is None or total > best:
            best = total
    return best / k
