def max_equal_sum(stack1: list[int], stack2: list[int], stack3: list[int]) -> int:
    # Wrong on purpose: cut the stack whose top item is largest, not the one with the largest sum.
    stacks = [stack1, stack2, stack3]
    sums = [sum(s) for s in stacks]
    tops = [len(s) - 1 for s in stacks]
    while sums[0] != sums[1] or sums[1] != sums[2]:
        k = max(range(3), key=lambda i: stacks[i][tops[i]] if tops[i] >= 0 else -1)
        sums[k] -= stacks[k][tops[k]]
        tops[k] -= 1
    return sums[0]
