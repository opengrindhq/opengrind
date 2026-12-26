def min_steps(n: int) -> int:
    if n == 1:
        return 0
    # move names the choice being tried, so a trace of the calls can be read.
    move = "−1"
    rest = min_steps(n - 1)
    if n % 2 == 0:
        move = "÷2"
        rest = min(rest, min_steps(n // 2))
    if n % 3 == 0:
        move = "÷3"
        rest = min(rest, min_steps(n // 3))
    fewest = rest + 1
    return fewest
