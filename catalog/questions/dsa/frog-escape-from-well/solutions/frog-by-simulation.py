def frog_jumps(depth: int, up: int, down: int) -> int:
    height = 0
    jumps = 0
    while True:
        jumps += 1
        height += up
        if height >= depth:
            return jumps
        height -= down
