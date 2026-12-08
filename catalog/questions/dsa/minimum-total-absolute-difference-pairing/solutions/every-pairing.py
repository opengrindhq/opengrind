from itertools import permutations


def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    best = None
    for perm in permutations(range(len(second))):
        total = sum(abs(first[i] - second[perm[i]]) for i in range(len(first)))
        if best is None or total < best:
            best = total
    return best
