def two_egg_drop(n: int) -> int:
    moves = 0
    covered = 0  # floors the planned drops can settle so far
    while covered < n:
        moves += 1
        # The next drop in the plan covers one floor more than the drop after it.
        covered += moves
    return moves
