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
    # A block that reaches over the middle copies: a prefix of the first copy, a suffix of the last,
    # and every middle copy whole. Each one adds the copy total, so it is only worth it when positive.
    best_prefix = max(0, max(accumulate(arr)))
    best_suffix = max(0, max(accumulate(reversed(arr))))
    across = best_prefix + best_suffix + (k - 2) * max(total, 0)
    return max(best_block(arr + arr), across) % MOD
