def distinct_in_ranges(nums: list[int], ops: list[list[int]]) -> list[int]:
    # Wrong on purpose: update operations are skipped, so every query sees the original numbers.
    answers = []
    for op in ops:
        if op[0] == 1:
            answers.append(len(set(nums[op[1] - 1:op[2]])))
    return answers
