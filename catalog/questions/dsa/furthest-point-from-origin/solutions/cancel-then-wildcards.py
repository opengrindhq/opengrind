def furthest_distance_from_origin(moves: str) -> int:
    left = moves.count("L")
    right = moves.count("R")
    wildcards = len(moves) - left - right
    return abs(left - right) + wildcards
