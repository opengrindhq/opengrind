import heapq


def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = [0] * len(nums)
    # Entries are (negated best sum, position). Positions that have left the window are dropped lazily.
    heap: list[tuple[int, int]] = []
    for i, value in enumerate(nums):
        while heap and heap[0][1] < i - k:
            heapq.heappop(heap)
        carried = max(0, -heap[0][0]) if heap else 0
        best_ending[i] = value + carried
        heapq.heappush(heap, (-best_ending[i], i))
    return max(best_ending)
