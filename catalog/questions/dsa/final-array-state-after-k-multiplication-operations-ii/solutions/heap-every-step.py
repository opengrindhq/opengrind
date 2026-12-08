import heapq

MOD = 10**9 + 7


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    vals = list(nums)
    heap = [(v, i) for i, v in enumerate(vals)]
    heapq.heapify(heap)
    for _ in range(k):
        v, i = heapq.heappop(heap)
        vals[i] = v * multiplier
        heapq.heappush(heap, (vals[i], i))
    return [v % MOD for v in vals]
