def minimum_steps(s: str) -> int:
    balls = list(s)
    steps = 0
    swapped = True
    while swapped:
        swapped = False
        for i in range(len(balls) - 1):
            if balls[i] == "1" and balls[i + 1] == "0":
                balls[i], balls[i + 1] = balls[i + 1], balls[i]
                steps += 1
                swapped = True
    return steps
