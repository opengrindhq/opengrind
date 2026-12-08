def final_position_of_snake(n: int, commands: list[str]) -> int:
    # Wrong on purpose: reads the row and column the wrong way round.
    row, col = 0, 0
    for command in commands:
        if command == "UP":
            row -= 1
        elif command == "DOWN":
            row += 1
        elif command == "LEFT":
            col -= 1
        else:
            col += 1
    return col * n + row
