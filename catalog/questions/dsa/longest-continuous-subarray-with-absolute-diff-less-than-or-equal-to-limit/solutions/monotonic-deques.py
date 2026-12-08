from collections import deque


def longest_subarray(nums: list[int], limit: int) -> int:
    largest = deque()  # indices whose values decrease from front to back
    smallest = deque()  # indices whose values increase from front to back
    left = 0
    best = 0
    for right, value in enumerate(nums):
        while largest and nums[largest[-1]] <= value:
            largest.pop()
        largest.append(right)
        while smallest and nums[smallest[-1]] >= value:
            smallest.pop()
        smallest.append(right)
        while nums[largest[0]] - nums[smallest[0]] > limit:
            left += 1
            if largest[0] < left:
                largest.popleft()
            if smallest[0] < left:
                smallest.popleft()
        best = max(best, right - left + 1)
    return best
