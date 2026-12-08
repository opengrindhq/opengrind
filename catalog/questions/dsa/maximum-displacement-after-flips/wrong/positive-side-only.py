def max_displacement(commands: str, flips: int) -> int:
    # Wrong on purpose: only the best end point going up is considered.
    forward = commands.count('S')
    back = len(commands) - forward
    start = forward - back
    up = start - 2 * flips + 4 * min(flips, back)
    return abs(up)
