from itertools import accumulate


def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: every block must hold at least one value, so the empty block is never the answer.
    def best_block(values):
        best = current = values[0]
        for x in values[1:]:
            current = max(x, current + x)
            best = max(best, current)
        return best

    if k == 1:
        return best_block(arr) % (10**9 + 7)
    total = sum(arr)
    across = max(accumulate(arr)) + max(accumulate(reversed(arr))) + (k - 2) * max(total, 0)
    return max(best_block(arr + arr), across) % (10**9 + 7)
