def k_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: the answer is the largest sum minus one single absolute value, never a group of values.
    total = sum(x for x in nums if x > 0)
    if k == 1:
        return total
    values = sorted(abs(x) for x in nums)
    return total - values[min(k - 2, len(values) - 1)]
