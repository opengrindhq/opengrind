def min_jump_length(obstacles: list[int]) -> int:
    jump = 1
    while True:
        hit = False
        for i, obstacle in enumerate(obstacles):
            remainder = obstacle % jump
            if remainder == 0:
                hit = True
                break
        if not hit:
            return jump
        jump += 1
