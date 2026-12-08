from itertools import permutations


def min_cost(n: int, cuts: list[int]) -> int:
    best = None
    for order in permutations(cuts):
        pieces = [(0, n)]
        total = 0
        for c in order:
            for index, (a, b) in enumerate(pieces):
                if a < c < b:
                    total += b - a
                    pieces[index:index + 1] = [(a, c), (c, b)]
                    break
        if best is None or total < best:
            best = total
    return best
