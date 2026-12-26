def pass_the_pillow(n: int, time: int) -> int:
    # Wrong on purpose: treats the line as a circle and goes from person n to person 1, never turning around.
    return time % n + 1
