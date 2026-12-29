def final_position_of_snake(n: int, commands: list[str]) -> int:
    cells = []
    number = 0
    for r in range(n):
        line = list(range(number, number + n))
        cells.append(line)
        number += n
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
    return cells[row][col]
