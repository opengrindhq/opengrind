import sys
from collections import Counter


def min_changes(nums, k):
    # One call for each group: raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), k + 100))
    INF = float("inf")
    groups = [Counter(nums[j::k]) for j in range(k)]
    sizes = [len(nums[j::k]) for j in range(k)]
    # later[j] is what groups j, j + 1, ... cost when each simply keeps its most common value.
    later = [0] * (k + 1)
    for j in range(k - 1, -1, -1):
        later[j] = later[j + 1] + sizes[j] - max(groups[j].values())

    def choose(j, made):
        if j == k:
            return 0 if made == 0 else INF
        size = sizes[j]
        # A value the group doesn't hold can cancel any XOR, so the later groups are free to keep their most common value.
        best = size + later[j + 1]
        for v, c in groups[j].items():
            cost = size - c
            after = choose(j + 1, made ^ v)
            total = cost + after
            best = min(best, total)
        return best

    result = choose(0, 0)
    return result
