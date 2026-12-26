def final_value_after_operations(operations: list[str]) -> int:
    # Wrong on purpose: the postfix increment X++ is skipped, as if it left X unchanged.
    x = 0
    for op in operations:
        if op == "++X":
            x += 1
        elif op in ("--X", "X--"):
            x -= 1
    return x
