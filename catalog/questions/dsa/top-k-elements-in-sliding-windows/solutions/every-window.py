def top_in_windows(nums: list[int], size: int, top: int) -> list[list[int]]:
    return [sorted(nums[s:s + size], reverse=True)[:top] for s in range(len(nums) - size + 1)]
