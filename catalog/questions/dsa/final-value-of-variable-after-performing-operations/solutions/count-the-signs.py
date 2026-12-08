def final_value_after_operations(operations: list[str]) -> int:
    x = 0
    for op in operations:
        x += 1 if "+" in op else -1
    return x
