from math import gcd


def can_sort_with_gcd_swaps(nums: list[int]) -> bool:
    n = len(nums)
    # Every position starts in a group of its own, named by its index.
    group = list(range(n))
    for i in range(n - 1):
        for j in range(i + 1, n):
            shared = gcd(nums[i], nums[j])
            if shared > 1 and group[i] != group[j]:
                old, now = group[j], group[i]
                group = [now if g == old else g for g in group]
    # order[i] is where the value that belongs at position i stands now.
    order = sorted(range(n), key=lambda k: nums[k])
    for pos in range(n):
        if group[pos] != group[order[pos]]:
            return False
    return True
