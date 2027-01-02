import heapq

MOD = 10**9 + 7


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    # Wrong on purpose: each value is reduced modulo 10^9 + 7 as soon as it is multiplied, so later
    # comparisons use the reduced value.
    vals = list(nums)
    heap = [(v, i) for i, v in enumerate(vals)]
    heapq.heapify(heap)
    for step in range(1, k + 1):
        v, i = heapq.heappop(heap)
        full = v * multiplier
        vals[i] = full % MOD
        heapq.heappush(heap, (vals[i], i))
    return vals
