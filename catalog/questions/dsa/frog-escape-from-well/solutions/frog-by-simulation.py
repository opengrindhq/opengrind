def frog_jumps(depth: int, up: int, down: int) -> int:
    height = 0
    jumps = 0
    while True:
        jumps += 1
        top = height + up
        if top >= depth:
            return jumps  # out: no slide after this jump
        height = top - down
