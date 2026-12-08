from typing import List


def trap(height: List[int]) -> int:
    peak = height.index(max(height))
    left_level = max(height[:peak], default=0)
    right_level = max(height[peak + 1:], default=0)
    total = 0
    for i in range(peak):
        total += max(0, left_level - height[i])
    for i in range(peak + 1, len(height)):
        total += max(0, right_level - height[i])
    return total
