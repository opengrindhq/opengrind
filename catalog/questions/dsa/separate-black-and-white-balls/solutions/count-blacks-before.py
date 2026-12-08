def minimum_steps(s: str) -> int:
    blacks = 0
    steps = 0
    for ball in s:
        if ball == "1":
            blacks += 1
        else:
            steps += blacks
    return steps
