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
            total -= heapq.heappop(negatives)
            count += 1
    return count
