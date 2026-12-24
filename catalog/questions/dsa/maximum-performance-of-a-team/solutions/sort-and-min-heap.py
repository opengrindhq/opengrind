import heapq


def max_performance(n: int, speed: list[int], efficiency: list[int], k: int) -> int:
    workers = sorted(zip(efficiency, speed), reverse=True)
    heap = []
    speed_sum = 0
    best = 0

    for eff, spd in workers:
        heapq.heappush(heap, spd)
        speed_sum += spd
        if len(heap) > k:
            # The slowest leaves. k others at least as fast are held, and they stay allowed.
            dropped = heapq.heappop(heap)
            speed_sum -= dropped
        # Everyone held has an efficiency of at least eff.
        performance = speed_sum * eff
        best = max(best, performance)

    return best % 1_000_000_007
