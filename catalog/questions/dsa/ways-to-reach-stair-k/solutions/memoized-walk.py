from functools import lru_cache


def ways_to_reach_stair(k: int) -> int:
    @lru_cache(maxsize=None)
    def ways(stair: int, jump: int, after_down: bool) -> int:
        if stair > k + 1:
            return 0  # from above k + 1, no step down chain can come back to k
        total = 1 if stair == k else 0
        total += ways(stair + 2 ** jump, jump + 1, False)
        if stair > 0 and not after_down:
            total += ways(stair - 1, jump, True)
        return total

    return ways(1, 0, False)
