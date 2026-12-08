def final_direction(moves: str) -> str:
    # Wrong on purpose: L and R are read the wrong way round.
    names = 'NESW'
    d = 0
    for c in moves:
        if c == 'R':
            d -= 1
        else:
            d += 1
    return names[d % 4]
