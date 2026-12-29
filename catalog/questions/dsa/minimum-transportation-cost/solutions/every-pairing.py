from itertools import permutations


def min_transport_cost(weights: list[int], categories: list[int]) -> int:
    zeros = [w for w, c in zip(weights, categories) if c == 0]
    ones = [w for w, c in zip(weights, categories) if c == 1]
    if len(zeros) != len(ones):
        return -1
    best = None
    for perm in permutations(range(len(ones))):
        partners = [ones[j] for j in perm]
        costs = [max(a, b) for a, b in zip(zeros, partners)]
        total = sum(costs)
        if best is None or total < best:
            best = total
    return best
