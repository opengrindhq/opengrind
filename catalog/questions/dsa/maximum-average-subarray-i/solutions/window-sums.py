def find_max_average(nums: list[int], k: int) -> float:
    best = None
    for start in range(len(nums) - k + 1):
        total = sum(nums[j] for j in range(start, start + k))  # every number of this block, from scratch
        if best is None or total > best:
            best = total
    return best / k
