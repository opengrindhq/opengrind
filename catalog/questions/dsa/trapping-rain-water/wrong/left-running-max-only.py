from typing import List


def trap(height: List[int]) -> int:
    total = 0
    tallest = 0
    for h in height:
        tallest = max(tallest, h)
        total += tallest - h
    return total
