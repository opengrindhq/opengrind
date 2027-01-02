def final_direction(moves: str) -> str:
    right_of = {'N': 'E', 'E': 'S', 'S': 'W', 'W': 'N'}
    left_of = {'N': 'W', 'W': 'S', 'S': 'E', 'E': 'N'}
    heading = 'N'
    for turn in moves:
        if turn == 'R':
            heading = right_of[heading]
        else:
            heading = left_of[heading]
    return heading
