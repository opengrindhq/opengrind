import itertools


def find_permutation(nums):
    n = len(nums)
    best_cost, best_perm = None, None
    # itertools yields orders smallest first, so keeping only strict improvements returns the lexicographic first.
    for perm in itertools.permutations(range(n)):
        cost = sum(abs(perm[i] - nums[perm[(i + 1) % n]]) for i in range(n))
        if best_cost is None or cost < best_cost:
            best_cost, best_perm = cost, list(perm)
    return best_perm
