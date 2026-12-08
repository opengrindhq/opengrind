from itertools import permutations


def permute_unique(nums):
    seen = set()
    result = []
    for p in permutations(nums):
        if p not in seen:
            seen.add(p)
            result.append(list(p))
    return result
