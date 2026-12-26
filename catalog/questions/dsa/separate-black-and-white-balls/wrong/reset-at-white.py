def minimum_steps(s: str) -> int:
    # wrong: the count of black balls goes back to 0 after every white ball
    blacks = 0
    steps = 0
    for ball in s:
        if ball == "1":
            blacks += 1
        else:
            steps += blacks
            blacks = 0
    return steps
