def frog_jumps(depth: int, up: int, down: int) -> int:
    # Wrong on purpose: treats the last jump like all the others, as if the frog slid back after it.
    step = up - down
    return -(-depth // step)
