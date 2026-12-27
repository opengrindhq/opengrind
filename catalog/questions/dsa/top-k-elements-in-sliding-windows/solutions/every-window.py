def top_in_windows(nums: list[int], size: int, top: int) -> list[list[int]]:
    result = []
    for start in range(len(nums) - size + 1):
        end = start + size - 1  # the window is start..end
        window = sorted(nums[start:end + 1], reverse=True)
        largest = window[:top]
        result.append(largest)
    return result
