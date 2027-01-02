def max_displacement(commands: str, flips: int) -> int:
    # Wrong on purpose: only the best end point going up is considered.
    forward = commands.count("S")
    back = len(commands) - forward
    start = forward - back
    up = start
    for flip in range(1, flips + 1):
        up_move = 2 if flip <= back else -2
        up += up_move
    return abs(up)
