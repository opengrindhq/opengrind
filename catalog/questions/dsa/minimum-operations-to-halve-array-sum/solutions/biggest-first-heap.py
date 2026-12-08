import heapq


def halve_array(nums: list[int]) -> int:
    heap = [-float(x) for x in nums]
    heapq.heapify(heap)
    total = float(sum(nums))
    removed = 0.0
    ops = 0
    while removed < total / 2:
        biggest = -heap[0]
        heapq.heapreplace(heap, -biggest / 2)
        removed += biggest / 2
        ops += 1
    return ops
