def max_displacement(commands: str, flips: int) -> int:
    forward = commands.count('S')
    back = len(commands) - forward
    start = forward - back
    up = start - 2 * flips + 4 * min(flips, back)
    down = start + 2 * flips - 4 * min(flips, forward)
    return max(abs(up), abs(down))
