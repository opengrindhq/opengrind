from functools import lru_cache


def max_sum(nums: list[int], k: int, m: int) -> int:
    # Wrong on purpose: any count from one to k is accepted, not exactly k.
    n = len(nums)

    @lru_cache(None)
    def exact(i: int, left: int):
        # Best total of exactly `left` subarrays inside nums[i:], or None if that cannot be done.
        if left == 0:
            return 0
        best = None
        if n - i >= left * m:
            best = exact(i + 1, left)
            for e in range(i + m, n + 1):
                rest = exact(e, left - 1)
                if rest is not None:
                    total = sum(nums[i:e]) + rest
                    if best is None or total > best:
                        best = total
        return best

    return max(v for v in (exact(0, j) for j in range(1, k + 1)) if v is not None)
