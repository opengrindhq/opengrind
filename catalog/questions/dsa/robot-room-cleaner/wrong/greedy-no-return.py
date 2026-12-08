def clean_room(robot):
    # Step into any unseen open neighbour and never walk back; stop when none is free.
    steps = [(-1, 0), (0, 1), (1, 0), (0, -1)]
    seen = {(0, 0)}
    row, col, facing = 0, 0, 0
    robot.clean()
    while True:
        moved = False
        for d in range(4):
            while facing != d:
                robot.turn_right()
                facing = (facing + 1) % 4
            r, c = row + steps[d][0], col + steps[d][1]
            if (r, c) not in seen and robot.move():
                seen.add((r, c))
                row, col = r, c
                robot.clean()
                moved = True
                break
        if not moved:
            return
