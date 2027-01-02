def frog_jumps(depth: int, up: int, down: int) -> int:
    if depth <= up:
        return 1
    step = up - down  # what one jump and slide gain
    gap = depth - up  # from here or higher, one jump gets out
    cycles = -(-gap // step)  # round up: a part of a cycle needs a whole one
    jumps = cycles + 1
    return jumps
