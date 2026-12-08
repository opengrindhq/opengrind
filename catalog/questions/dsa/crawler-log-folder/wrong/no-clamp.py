def min_operations(logs: list[str]) -> int:
    # Wrong on purpose: lets the depth go below the main folder instead of staying there.
    depth = 0
    for log in logs:
        if log == "../":
            depth -= 1
        elif log != "./":
            depth += 1
    return depth
