def frog_jumps(depth: int, up: int, down: int) -> int:
    if depth <= up:
        return 1
    step = up - down
    gap = depth - up
    cycles = -(-gap // step)
    return cycles + 1
