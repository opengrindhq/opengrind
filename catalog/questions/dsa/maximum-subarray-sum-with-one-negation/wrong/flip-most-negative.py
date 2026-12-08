def max_sum_with_one_negation(nums: list[int]) -> int:
    # Wrong on purpose: negate the most negative element once, then run a plain maximum subarray scan.
    i = min(range(len(nums)), key=lambda k: nums[k])
    flipped = list(nums)
    flipped[i] = -flipped[i]
    cur = best = flipped[0]
    for x in flipped[1:]:
        cur = max(cur + x, x)
        best = max(best, cur)
    return best
