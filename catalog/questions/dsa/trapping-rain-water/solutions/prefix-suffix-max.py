from typing import List


def trap(height: List[int]) -> int:
    n = len(height)
    left_max = [0] * n   # tallest column in height[0..i]
    right_max = [0] * n  # tallest column in height[i..n-1]
    left_max[0] = height[0]
    for i in range(1, n):
        left_max[i] = max(left_max[i - 1], height[i])
    right_max[n - 1] = height[n - 1]
    for i in range(n - 2, -1, -1):
        right_max[i] = max(right_max[i + 1], height[i])
    total = 0
    for i in range(n):
        level = min(left_max[i], right_max[i])
        water = level - height[i]
        total += water
    return total
