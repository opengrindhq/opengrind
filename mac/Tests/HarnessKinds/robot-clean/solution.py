def clean_room(robot):
    steps = [(-1, 0), (0, 1), (1, 0), (0, -1)]
    seen = set()

    def go_back():
        robot.turn_right()
        robot.turn_right()
        robot.move()
        robot.turn_right()
        robot.turn_right()

    def visit(row, col, facing):
        seen.add((row, col))
        robot.clean()
        for i in range(4):
            d = (facing + i) % 4
            nxt = (row + steps[d][0], col + steps[d][1])
            if nxt not in seen and robot.move():
                visit(nxt[0], nxt[1], d)
                go_back()
            robot.turn_right()

    visit(0, 0, 0)
