def square_is_white(coordinates: str) -> bool:
    column = ord(coordinates[0]) - ord("a") + 1
    row = int(coordinates[1])
    return column % 2 == 1 and row % 2 == 0
