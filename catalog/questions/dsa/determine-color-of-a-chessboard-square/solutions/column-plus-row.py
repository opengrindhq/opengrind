def square_is_white(coordinates: str) -> bool:
    column = ord(coordinates[0]) - ord("a") + 1
    row = int(coordinates[1])
    return (column + row) % 2 == 1
