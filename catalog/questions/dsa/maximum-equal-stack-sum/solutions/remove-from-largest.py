def max_equal_sum(stack1: list[int], stack2: list[int], stack3: list[int]) -> int:
    stacks = [stack1, stack2, stack3]
    sums = [sum(s) for s in stacks]
    tops = [len(s) - 1 for s in stacks]
    while sums[0] != sums[1] or sums[1] != sums[2]:
        # A shared sum can't exceed the smallest sum, so the largest stack has to come down.
        k = sums.index(max(sums))
        sums[k] -= stacks[k][tops[k]]
        tops[k] -= 1
    return sums[0]
