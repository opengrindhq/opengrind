def frog_jumps(depth: int, up: int, down: int) -> int:
    # Wrong on purpose: rounds the cycle count down.
    if depth <= up:
        return 1
    return (depth - up) // (up - down) + 1
