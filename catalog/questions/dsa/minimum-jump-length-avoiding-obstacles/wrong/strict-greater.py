def min_jump_length(obstacles: list[int]) -> int:
    # Wrong on purpose: an obstacle equal to the jump length is not counted as blocking.
    blocked = set(obstacles)
    top = max(obstacles)
    jump = 1
    while any(spot in blocked and spot > jump for spot in range(jump, top + 1, jump)):
        jump += 1
    return jump
