def final_direction(moves: str) -> str:
    names = 'NESW'
    d = 0
    for c in moves:
        if c == 'R':
            d += 1
        else:
            d -= 1
    return names[d % 4]
