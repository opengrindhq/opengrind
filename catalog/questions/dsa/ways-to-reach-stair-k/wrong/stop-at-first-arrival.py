from functools import lru_cache


def ways_to_reach_stair(k: int) -> int:
    # Wrong on purpose: a route stops the first time it reaches stair k, so it never goes back through it.
    @lru_cache(maxsize=None)
    def ways(stair: int, jump: int, after_down: bool) -> int:
        if stair > k + 1:
            return 0
        if stair == k:
            return 1
        total = ways(stair + 2 ** jump, jump + 1, False)
        if stair > 0 and not after_down:
            total += ways(stair - 1, jump, True)
        return total

    return ways(1, 0, False)
