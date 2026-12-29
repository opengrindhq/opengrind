import heapq


def min_sum_after_halving(nums: list[int], k: int) -> int:
    # heapq keeps the smallest item in front, so each element goes in as (-x, x): the largest element is in front.
    heap = [(-x, x) for x in nums]
    heapq.heapify(heap)
    for op in range(k):
        largest = heap[0][1]
        half = largest // 2
        saved = largest - half  # what this halving takes off the sum
        if saved == 0:
            break  # every element is 0
        heapq.heapreplace(heap, (-half, half))  # take the front out and put its half in
    return sum(x for _, x in heap)
