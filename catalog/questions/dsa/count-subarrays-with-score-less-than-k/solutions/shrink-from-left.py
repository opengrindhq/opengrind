def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    left = 0
    run_sum = 0
    for right, value in enumerate(nums):
        run_sum += value
        length = right - left + 1
        score = run_sum * length
        # A longer run from `left` scores even more, so this start is finished: move past it.
        while score >= k:
            run_sum -= nums[left]
            left += 1
            length -= 1
            score = run_sum * length
        # Every start from `left` to `right` gives a run scoring below k.
        total += length
    return total
