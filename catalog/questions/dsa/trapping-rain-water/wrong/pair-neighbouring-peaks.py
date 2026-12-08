from typing import List


def trap(height: List[int]) -> int:
    n = len(height)
    peaks = [i for i in range(n)
             if (i == 0 or height[i] >= height[i - 1]) and (i == n - 1 or height[i] >= height[i + 1])]
    total = 0
    for a, b in zip(peaks, peaks[1:]):
        level = min(height[a], height[b])
        for k in range(a + 1, b):
            total += max(0, level - height[k])
    return total
