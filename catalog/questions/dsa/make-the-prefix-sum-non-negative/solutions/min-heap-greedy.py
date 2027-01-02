import heapq


def min_operations(nums: list[int]) -> int:
    negatives = []
    total = 0
    count = 0
    for x in nums:
        total += x
        if x < 0:
            heapq.heappush(negatives, x)
        while total < 0:
            lowest = heapq.heappop(negatives)  # the most negative number passed so far
            total -= lowest
            count += 1
    return count
