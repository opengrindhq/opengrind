def max_equal_sum(stack1: list[int], stack2: list[int], stack3: list[int]) -> int:
    stacks = [stack1, stack2, stack3]
    sums = [sum(s) for s in stacks]
    tops = [len(s) - 1 for s in stacks]
    largest, limit = max(sums), min(sums)
    while largest > limit:
        # No shared sum can be above the smallest sum, so the largest stack has to come down.
        k = sums.index(largest)
        item = stacks[k][tops[k]]
        sums[k] -= item
        tops[k] -= 1
        largest, limit = max(sums), min(sums)
    return limit
