from collections import deque


def continuous_subarrays(nums: list[int]) -> int:
    highs: deque[int] = deque()  # indexes whose values decrease from front to back
    lows: deque[int] = deque()   # indexes whose values increase from front to back
    left = 0
    total = 0
    for right, value in enumerate(nums):
        while highs and nums[highs[-1]] <= value:
            highs.pop()
        highs.append(right)
        while lows and nums[lows[-1]] >= value:
            lows.pop()
        lows.append(right)
        while nums[highs[0]] - nums[lows[0]] > 2:
            left += 1
            if highs[0] < left:
                highs.popleft()
            if lows[0] < left:
                lows.popleft()
        total += right - left + 1
    return total
