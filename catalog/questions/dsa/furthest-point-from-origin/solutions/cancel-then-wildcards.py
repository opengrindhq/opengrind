def furthest_distance_from_origin(moves: str) -> int:
    left = right = wildcards = 0
    for move in moves:
        if move == "L":
            left += 1
        elif move == "R":
            right += 1
        else:
            wildcards += 1
    gap = abs(left - right)  # how far from 0 the fixed steps alone finish
    furthest = gap + wildcards
    return furthest
