def final_direction(moves: str) -> str:
    names = 'NESW'
    net = 0
    for turn in moves:
        if turn == 'R':
            net += 1
        else:
            net -= 1
    place = net % 4
    return names[place]
