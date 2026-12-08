def two_sum_less_than_k(nums: list[int], k: int) -> int:
    # Wrong on purpose: a total equal to the limit is accepted too.
    best = -1
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            total = nums[i] + nums[j]
            if total <= k and total > best:
                best = total
    return best
