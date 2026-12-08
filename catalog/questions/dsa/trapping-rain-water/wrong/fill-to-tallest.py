from typing import List


def trap(height: List[int]) -> int:
    top = max(height)
    return sum(top - h for h in height)
