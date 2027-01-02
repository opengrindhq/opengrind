def max_displacement(commands: str, flips: int) -> int:
    forward = 0
    for command in commands:
        if command == "S":
            forward += 1
    back = len(commands) - forward
    start = forward - back
    up = down = start
    for flip in range(1, flips + 1):
        up_move = 2 if flip <= back else -2
        down_move = -2 if flip <= forward else 2
        up += up_move
        down += down_move
    return max(abs(up), abs(down))
