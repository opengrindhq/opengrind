from itertools import permutations


def minimum_sum(num: int) -> int:
    digits = list(str(num))
    best = None
    for order in permutations(digits):
        for cut in (1, 2, 3):
            total = int("".join(order[:cut])) + int("".join(order[cut:]))
            if best is None or total < best:
                best = total
    return best
