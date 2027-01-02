def final_direction(moves: str) -> str:
    # Wrong on purpose: the sign of the total is thrown away, so lefts count as rights.
    names = 'NESW'
    net = 0
    for turn in moves:
        if turn == 'R':
            net += 1
        else:
            net -= 1
    return names[abs(net) % 4]
