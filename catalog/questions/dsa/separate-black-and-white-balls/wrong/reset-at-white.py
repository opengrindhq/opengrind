def minimum_steps(s: str) -> int:
    # wrong: the black-ball count restarts after every white ball
    blacks = 0
    steps = 0
    for ball in s:
        if ball == "1":
            blacks += 1
        else:
            steps += blacks
            blacks = 0
    return steps
