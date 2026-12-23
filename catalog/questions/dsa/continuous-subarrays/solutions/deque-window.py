from collections import deque


def continuous_subarrays(nums: list[int]) -> int:
    highs: deque[int] = deque()  # positions whose values fall from front to back
    lows: deque[int] = deque()  # positions whose values rise from front to back
    left = 0
    total = 0
    for right, value in enumerate(nums):
        while highs and nums[highs[-1]] <= value:
            highs.pop()  # no larger than value, and it leaves sooner
        highs.append(right)
        while lows and nums[lows[-1]] >= value:
            lows.pop()  # no smaller than value, and it leaves sooner
        lows.append(right)
        high, low = nums[highs[0]], nums[lows[0]]
        while (span := high - low) > 2:
            gone = left  # the leftmost value leaves the window
            left += 1
            if highs[0] == gone:
                highs.popleft()
            if lows[0] == gone:
                lows.popleft()
            high, low = nums[highs[0]], nums[lows[0]]
        total += (count := right - left + 1)  # the runs that end at right
    return total
