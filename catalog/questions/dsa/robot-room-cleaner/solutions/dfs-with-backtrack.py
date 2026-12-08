def clean_room(robot):
    # Absolute directions: 0 up, 1 right, 2 down, 3 left. The robot starts facing up.
    steps = [(-1, 0), (0, 1), (1, 0), (0, -1)]
    facing = 0

    def face(d):
        nonlocal facing
        while facing != d:
            robot.turn_right()
            facing = (facing + 1) % 4

    seen = {(0, 0)}
    robot.clean()
    stack = [[0, 0, 0]]  # row, col, next direction to try
    entered = []  # the direction taken into each cell on the stack, except the first
    while stack:
        frame = stack[-1]
        if frame[2] == 4:
            stack.pop()
            if entered:
                face((entered.pop() + 2) % 4)
                robot.move()
            continue
        d = frame[2]
        frame[2] += 1
        r, c = frame[0] + steps[d][0], frame[1] + steps[d][1]
        if (r, c) in seen:
            continue
        face(d)
        if robot.move():
            seen.add((r, c))
            robot.clean()
            stack.append([r, c, 0])
            entered.append(d)
