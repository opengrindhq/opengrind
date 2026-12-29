def min_jump_length(obstacles: list[int]) -> int:
    blocked = set(obstacles)
    top = max(obstacles)
    jump = 1
    while True:
        spot = jump
        while spot <= top and spot not in blocked:
            spot += jump
        if spot > top:
            return jump
        jump += 1
