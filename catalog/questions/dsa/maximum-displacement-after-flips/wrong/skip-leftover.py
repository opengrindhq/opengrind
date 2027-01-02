def max_displacement(commands: str, flips: int) -> int:
    # Wrong on purpose: changes that no longer help are left out, though exactly flips must be made.
    forward = commands.count("S")
    back = len(commands) - forward
    up = down = forward - back
    for flip in range(1, flips + 1):
        if flip <= back:
            up += 2
        if flip <= forward:
            down -= 2
    return max(abs(up), abs(down))
