import heapq


def max_kelements(nums: list[int], k: int) -> int:
    heap = list(nums)
    heapq.heapify_max(heap)  # a max-heap: heap[0] is always the largest number
    score = 0
    for move in range(k):
        largest = heapq.heappop_max(heap)
        score += largest
        reduced = (largest + 2) // 3  # a third, rounded up
        heapq.heappush_max(heap, reduced)
    return score
