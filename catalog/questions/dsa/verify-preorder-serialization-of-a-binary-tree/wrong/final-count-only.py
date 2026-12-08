def is_valid_serialization(preorder: str) -> bool:
    # Wrong on purpose: the waiting-place count is only checked at the end, never while reading.
    waiting = 1
    for item in preorder.split(","):
        waiting -= 1
        if item != "#":
            waiting += 2
    return waiting == 0
