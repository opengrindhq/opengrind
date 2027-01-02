import sys

MOD = 1000000007


def count_partitions(n: int, k: int) -> int:
    # Each call fixes one group, so the calls go k deep. Raise the limit if needed, never lower it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), k + 100))

    def count_lists(left, groups, smallest):
        if groups <= 1:
            # The last group takes all that is left.
            return 1
        lists = 0
        # Every later group is at least as big, so `groups` groups of this size must fit.
        for size in range(smallest, left // groups + 1):
            rest = left - size
            found = count_lists(rest, groups - 1, size)
            so_far = (lists + found) % MOD
            lists = so_far
        return lists

    result = count_lists(n, k, 1)
    return result
