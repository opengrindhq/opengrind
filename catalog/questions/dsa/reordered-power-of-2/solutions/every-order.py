from itertools import permutations


def reordered_power_of2(n):
    for arrangement in permutations(str(n)):
        if arrangement[0] == "0":
            continue
        value = int("".join(arrangement))
        rest = value & (value - 1)  # value with its lowest 1 bit taken away
        if rest == 0:
            return True
    return False
