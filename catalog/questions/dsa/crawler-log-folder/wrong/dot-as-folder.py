def min_operations(logs: list[str]) -> int:
    # Wrong on purpose: counts "./" as a move into a child folder.
    depth = 0
    for log in logs:
        if log == "../":
            depth = max(0, depth - 1)
        else:
            depth += 1
    return depth
