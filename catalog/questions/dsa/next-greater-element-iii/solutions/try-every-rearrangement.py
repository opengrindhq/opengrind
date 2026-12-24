from itertools import permutations


def next_greater_element(n: int) -> int:
    limit = 2**31 - 1
    made = [int("".join(arrangement)) for arrangement in permutations(str(n))]
    best = None
    for value in made:
        if value > n and (best is None or value < best):
            best = value
    if best is None or best > limit:
        return -1
    return best
