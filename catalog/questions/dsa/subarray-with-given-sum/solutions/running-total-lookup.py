def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    # Each running total, with the position where a run right after it starts.
    first_start = {0: 0}
    total = 0
    for end, value in enumerate(nums):
        total += value
        need = total - target  # the total just before a run that ends here and adds up to target
        # Look up before storing this total, so the run found is never empty.
        if need in first_start:
            start = first_start[need]
            return [start, end]
        after = end + 1  # where a run right after this total starts
        first_start.setdefault(total, after)
    return [-1, -1]
