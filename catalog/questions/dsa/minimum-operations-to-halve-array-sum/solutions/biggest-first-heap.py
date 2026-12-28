import heapq


def halve_array(nums: list[int]) -> int:
    # heapq keeps the smallest item in front, so each number goes in as (-x, x): the biggest number is in front.
    heap = [(-x, x) for x in nums]
    heapq.heapify(heap)
    total = sum(nums)
    goal = total / 2
    removed = 0
    ops = 0
    while removed < goal:
        biggest = heap[0][1]
        half = biggest / 2  # one half leaves the sum, the other goes back
        heapq.heapreplace(heap, (-half, half))
        removed += half
        ops += 1
    return ops
