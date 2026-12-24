import heapq


def constrained_subset_sum(nums: list[int], k: int) -> int:
    best_ending = []  # best_ending[i]: the largest sum of a valid subsequence whose last pick is i
    heap: list[tuple[int, int]] = []  # (negated best sum, position), so the largest sum is on top
    for i, value in enumerate(nums):
        start = max(0, i - k)  # the furthest earlier pick in reach
        while heap and heap[0][1] < start:
            stale = heapq.heappop(heap)[1]  # it is out of reach for good
        top = heap[0][1] if heap else None
        # A negative sum is never carried: starting fresh is better.
        carried = max(0, best_ending[top]) if heap else 0
        best_ending.append(value + carried)
        heapq.heappush(heap, (-best_ending[i], i))
    return max(best_ending)
