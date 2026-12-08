import heapq


def max_performance(n: int, speed: list[int], efficiency: list[int], k: int) -> int:
    workers = sorted(zip(efficiency, speed), reverse=True)
    heap = []
    speed_sum = 0
    best = 0
    MOD = 1_000_000_007

    for eff, spd in workers:
        heapq.heappush(heap, spd)
        speed_sum += spd
        if len(heap) > k:
            speed_sum -= heapq.heappop(heap)
        best = max(best, (speed_sum * eff) % MOD)

    return best
