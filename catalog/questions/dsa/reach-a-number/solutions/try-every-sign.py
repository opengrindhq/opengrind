from itertools import product


def reach_number(target):
    moves = 1
    while True:
        for signs in product((1, -1), repeat=moves):
            route = [sign * (i + 1) for i, sign in enumerate(signs)]
            spot = sum(route)
            if spot == target:
                return moves
        moves += 1
