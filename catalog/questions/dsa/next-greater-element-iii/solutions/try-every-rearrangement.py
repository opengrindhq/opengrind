from itertools import permutations


def next_greater_element(n: int) -> int:
    best = None
    for arrangement in set(permutations(str(n))):
        value = int("".join(arrangement))
        if value > n and (best is None or value < best):
            best = value
    if best is None or best > 2**31 - 1:
        return -1
    return best
