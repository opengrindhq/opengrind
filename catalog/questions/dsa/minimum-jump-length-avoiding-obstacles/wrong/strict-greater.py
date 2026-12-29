def min_jump_length(obstacles: list[int]) -> int:
    # Wrong on purpose: an obstacle equal to the jump length is not counted as blocking.
    blocked = set(obstacles)
    top = max(obstacles)
    jump = 1
    while True:
        spot = jump
        while spot <= top and not (spot in blocked and spot > jump):
            spot += jump
        if spot > top:
            return jump
        jump += 1
