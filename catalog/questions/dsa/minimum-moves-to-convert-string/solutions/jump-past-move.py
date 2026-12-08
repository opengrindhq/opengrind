def minimum_moves(s: str) -> int:
    moves = 0
    i = 0
    while i < len(s):
        if s[i] == "X":
            # The move starting here covers this X and reaches furthest right, so skip past it.
            moves += 1
            i += 3
        else:
            i += 1
    return moves
