def validate_stack_sequences(pushed: list[int], popped: list[int]) -> bool:
    # Wrong on purpose: checks only that popped is a subsequence of pushed.
    j = 0
    for value in pushed:
        if j < len(popped) and value == popped[j]:
            j += 1
    return j == len(popped)
