import itertools


def find_permutation(nums):
    n = len(nums)
    best_cost, best_perm = None, None
    # The orders come smallest first, so replacing the best only on a lower cost keeps the first of equals.
    for perm in itertools.permutations(range(n)):
        steps = [abs(perm[i] - nums[perm[(i + 1) % n]]) for i in range(n)]
        cost = sum(steps)
        if best_cost is None or cost < best_cost:
            best_cost, best_perm = cost, list(perm)
    return best_perm
