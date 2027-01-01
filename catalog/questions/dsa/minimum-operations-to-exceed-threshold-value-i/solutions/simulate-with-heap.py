import heapq


def min_operations(nums: list[int], k: int) -> int:
    heap = list(nums)
    heapq.heapify(heap)
    operations = 0
    while heap and heap[0] < k:
        smallest = heapq.heappop(heap)
        operations += 1
    return operations
