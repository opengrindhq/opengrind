def pass_the_pillow(n: int, time: int) -> int:
    cycle = 2 * (n - 1)
    t = time % cycle
    return 1 + min(t, cycle - t)
