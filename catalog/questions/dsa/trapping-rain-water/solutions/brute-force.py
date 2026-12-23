from typing import List


def trap(height: List[int]) -> int:
    n = len(height)
    total = 0
    for i in range(n):
        # Both scans include column i itself, so the level is never below height[i]
        # and no clamping at zero is needed.
        left_max = 0
        for j in range(i + 1):
            left_max = max(left_max, height[j])
        right_max = 0
        for j in range(i, n):
            right_max = max(right_max, height[j])
        level = min(left_max, right_max)
        water = level - height[i]
        total += water
    return total
