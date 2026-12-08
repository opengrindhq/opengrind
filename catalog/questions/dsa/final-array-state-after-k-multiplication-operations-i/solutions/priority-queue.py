import heapq


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    heap = [(val, idx) for idx, val in enumerate(nums)]
    heapq.heapify(heap)
    for _ in range(k):
        val, idx = heapq.heappop(heap)
        heapq.heappush(heap, (val * multiplier, idx))
    res = list(nums)
    for val, idx in heap:
        res[idx] = val
    return res
