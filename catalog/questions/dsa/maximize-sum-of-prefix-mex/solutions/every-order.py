from itertools import permutations


def max_prefix_mex_sum(arr: list[int]) -> int:
    best = 0
    for order in permutations(arr):
        seen = set()
        mex = 0
        mexes = []
        for value in order:
            seen.add(value)
            while mex in seen:
                mex += 1
            mexes.append(mex)
        total = sum(mexes)
        best = max(best, total)
    return best
