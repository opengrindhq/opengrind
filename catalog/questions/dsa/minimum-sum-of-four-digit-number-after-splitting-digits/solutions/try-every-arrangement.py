from itertools import permutations


def minimum_sum(num: int) -> int:
    digits = list(str(num))
    best = None
    for order in permutations(digits):
        for cut in (1, 2, 3):
            # The digits before the cut make one number, and the rest make the other.
            new1 = int("".join(order[:cut]))
            new2 = int("".join(order[cut:]))
            total = new1 + new2
            if best is None or total < best:
                best = total
    return best
