from itertools import combinations


def sum_of_powers(nums, k):
    total = 0
    for group in combinations(nums, k):
        ordered = sorted(group)
        gaps = [ordered[i + 1] - ordered[i] for i in range(k - 1)]
        power = min(gaps)
        total += power
    return total % (10**9 + 7)
