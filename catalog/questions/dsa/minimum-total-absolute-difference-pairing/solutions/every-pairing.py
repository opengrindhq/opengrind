from itertools import permutations


def min_absorbed_energy(first: list[int], second: list[int]) -> int:
    best = None
    for perm in permutations(range(len(second))):
        partners = [second[j] for j in perm]
        costs = [abs(x - y) for x, y in zip(first, partners)]
        total = sum(costs)
        if best is None or total < best:
            best = total
    return best
