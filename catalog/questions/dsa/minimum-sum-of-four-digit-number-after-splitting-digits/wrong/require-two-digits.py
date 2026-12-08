from itertools import permutations


def minimum_sum(num: int) -> int:
    # Wrong on purpose: both numbers must have two digits, so a leading zero is never allowed.
    digits = str(num)
    best = None
    for order in permutations(digits):
        left = int("".join(order[:2]))
        right = int("".join(order[2:]))
        if left < 10 or right < 10:
            continue
        total = left + right
        if best is None or total < best:
            best = total
    return best
