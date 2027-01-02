import heapq

MOD = 10**9 + 7


def get_final_state(nums: list[int], k: int, multiplier: int) -> list[int]:
    vals = list(nums)
    heap = [(v, i) for i, v in enumerate(vals)]  # pairs compare by value, then by position
    heapq.heapify(heap)
    for step in range(1, k + 1):
        v, i = heapq.heappop(heap)
        grown = v * multiplier  # kept at full size, so the next comparison is right
        vals[i] = grown
        heapq.heappush(heap, (grown, i))
    return [v % MOD for v in vals]
