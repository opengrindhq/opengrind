from typing import List


def trap(height: List[int]) -> int:
    left, right = 0, len(height) - 1
    left_max = right_max = 0
    total = 0
    while left < right:
        # The shorter side's level is settled: the column under the other
        # pointer is at least as tall as everything seen from this side.
        if height[left] < height[right]:
            h = height[left]
            left_max = max(left_max, h)
            water = left_max - h
            total += water
            left += 1
        else:
            h = height[right]
            right_max = max(right_max, h)
            water = right_max - h
            total += water
            right -= 1
    return total
