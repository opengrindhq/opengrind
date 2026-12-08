from itertools import permutations


def count_arrangement(n):
    count = 0
    for perm in permutations(range(1, n + 1)):
        if all(v % i == 0 or i % v == 0 for i, v in enumerate(perm, 1)):
            count += 1
    return count
