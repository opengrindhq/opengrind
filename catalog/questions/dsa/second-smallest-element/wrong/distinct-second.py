def second_smallest(nums: list[int]) -> int:
    # Wrong on purpose: repeats of the smallest value are skipped, so the second is a different value.
    first = second = float('inf')
    for x in nums:
        if x < first:
            second = first
            first = x
        elif x < second and x != first:
            second = x
    return second
