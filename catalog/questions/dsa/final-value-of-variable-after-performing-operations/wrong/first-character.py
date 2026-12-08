def final_value_after_operations(operations: list[str]) -> int:
    # Wrong on purpose: only the first character is read, so X++ counts as a decrement.
    x = 0
    for op in operations:
        x += 1 if op[0] == "+" else -1
    return x
