import heapq


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    heap = [(val, idx) for idx, val in enumerate(nums)]  # pairs compare by number, then by index
    heapq.heapify(heap)
    for op in range(k):
        val, idx = heapq.heappop(heap)
        grown = val * multiplier
        heapq.heappush(heap, (grown, idx))
    res = list(nums)
    for val, idx in heap:
        res[idx] = val
    return res
