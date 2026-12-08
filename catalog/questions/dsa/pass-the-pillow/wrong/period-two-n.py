def pass_the_pillow(n: int, time: int) -> int:
    # Wrong on purpose: uses a trip of 2n seconds instead of 2(n - 1).
    cycle = 2 * n
    t = time % cycle
    return 1 + min(t, cycle - t)
