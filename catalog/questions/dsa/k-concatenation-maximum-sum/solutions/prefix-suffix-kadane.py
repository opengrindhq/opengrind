from itertools import accumulate

MOD = 10**9 + 7


def best_block(values: list[int]) -> int:
    # Largest sum of a block, the empty block included.
    best = current = 0
    for x in values:
        current = max(0, current + x)
        best = max(best, current)
    return best


def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    if k == 1:
        return best_block(arr) % MOD
    total = sum(arr)
    # A block from the first copy to the last: a suffix of the first, every middle copy whole, a prefix
    # of the last. Each middle copy adds the total of one copy, so take them only when that is positive.
    best_prefix = max(0, max(accumulate(arr)))
    best_suffix = max(0, max(accumulate(reversed(arr))))
    across = best_prefix + best_suffix + (k - 2) * max(total, 0)
    return max(best_block(arr + arr), across) % MOD
