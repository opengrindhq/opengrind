def furthest_distance_from_origin(moves: str) -> int:
    position = 0
    for move in moves:
        if move == "L":
            position -= 1
        else:
            position += 1  # a wildcard always goes right
    return abs(position)
