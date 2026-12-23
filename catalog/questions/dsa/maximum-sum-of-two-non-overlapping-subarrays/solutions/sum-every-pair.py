def max_sum_two_no_overlap(nums: list[int], first_len: int, second_len: int) -> int:
    n = len(nums)
    best = -1
    # Every start of the first run against every start of the second run, summed directly.
    for a in range(n - first_len + 1):
        for b in range(n - second_len + 1):
            if a + first_len <= b or b + second_len <= a:
                total = sum(nums[i] for i in range(a, a + first_len)) + sum(nums[i] for i in range(b, b + second_len))
                best = max(best, total)
    return best
