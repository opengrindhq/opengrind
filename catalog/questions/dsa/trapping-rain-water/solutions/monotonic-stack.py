from typing import List


def trap(height: List[int]) -> int:
    total = 0
    stack = []  # indices; their heights never increase from bottom to top
    for i, h in enumerate(height):
        while stack and height[stack[-1]] < h:
            floor = stack.pop()
            if not stack:
                break  # no wall on the left: this layer runs off the left end
            left = stack[-1]
            level = min(height[left], h)
            width = i - left - 1
            base = height[floor]
            depth = level - base
            water = width * depth
            total += water
        stack.append(i)
    return total
