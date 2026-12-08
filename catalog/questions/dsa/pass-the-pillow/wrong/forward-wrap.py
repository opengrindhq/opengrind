def pass_the_pillow(n: int, time: int) -> int:
    # Wrong on purpose: treats the line as a loop and wraps back to person 1 instead of turning around.
    return time % n + 1
