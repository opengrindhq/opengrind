def clean_room(robot):
    # Walk straight, turn right when blocked, and stop once back on the start cell.
    steps = [(-1, 0), (0, 1), (1, 0), (0, -1)]
    row, col, facing = 0, 0, 0
    robot.clean()
    while True:
        if robot.move():
            row, col = row + steps[facing][0], col + steps[facing][1]
            robot.clean()
        else:
            robot.turn_right()
            facing = (facing + 1) % 4
        if (row, col) == (0, 0):
            return
