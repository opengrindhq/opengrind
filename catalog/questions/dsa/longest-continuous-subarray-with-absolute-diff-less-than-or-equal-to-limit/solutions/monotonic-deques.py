from collections import deque


def longest_subarray(nums: list[int], limit: int) -> int:
    largest = deque()  # positions whose values fall from front to back
    smallest = deque()  # positions whose values rise from front to back
    left = 0
    best = 0
    for right, value in enumerate(nums):
        while largest and nums[largest[-1]] <= value:
            largest.pop()  # no larger than value, and it leaves sooner
        largest.append(right)
        while smallest and nums[smallest[-1]] >= value:
            smallest.pop()  # no smaller than value, and it leaves sooner
        smallest.append(right)
        high, low = nums[largest[0]], nums[smallest[0]]
        while (spread := high - low) > limit:
            gone = left  # the leftmost value leaves the run
            left += 1
            if largest[0] == gone:
                largest.popleft()
            if smallest[0] == gone:
                smallest.popleft()
            high, low = nums[largest[0]], nums[smallest[0]]
        best = max(best, length := right - left + 1)
    return best
