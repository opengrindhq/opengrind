from itertools import product


def reach_number(target):
    moves = 1
    while True:
        for signs in product((1, -1), repeat=moves):
            if sum(sign * (i + 1) for i, sign in enumerate(signs)) == target:
                return moves
        moves += 1
