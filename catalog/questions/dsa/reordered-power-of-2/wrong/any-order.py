from itertools import permutations


def reordered_power_of2(n):
    # Wrong on purpose: arrangements that start with zero are allowed, so "02" counts as 2.
    for arrangement in permutations(str(n)):
        value = int("".join(arrangement))
        if value & (value - 1) == 0:
            return True
    return False
