from itertools import permutations


def reordered_power_of2(n):
    for arrangement in permutations(str(n)):
        if arrangement[0] == "0":
            continue
        value = int("".join(arrangement))
        if value & (value - 1) == 0:
            return True
    return False
