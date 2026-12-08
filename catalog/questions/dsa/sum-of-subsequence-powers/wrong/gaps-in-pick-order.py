from itertools import combinations


def sum_of_powers(nums, k):
    # Wrong on purpose: reads the gaps in the order the values were picked, without sorting the group first.
    total = 0
    for group in combinations(nums, k):
        total += min(abs(group[i + 1] - group[i]) for i in range(k - 1))
    return total % (10**9 + 7)
