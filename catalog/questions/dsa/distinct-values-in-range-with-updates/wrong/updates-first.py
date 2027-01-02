def distinct_in_ranges(nums: list[int], ops: list[list[int]]) -> list[int]:
    # Wrong on purpose: every update is applied before any query, so early queries see later changes.
    final = list(nums)
    for op in ops:
        if op[0] == 2:
            final[op[1] - 1] = op[2]
    return [len(set(final[op[1] - 1:op[2]])) for op in ops if op[0] == 1]
