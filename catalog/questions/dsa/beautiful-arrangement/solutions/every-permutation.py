from itertools import permutations


def count_arrangement(n):
    count = 0
    for perm in permutations(range(1, n + 1)):
        beautiful = True
        for pos in range(1, n + 1):
            v = perm[pos - 1]
            if v % pos != 0 and pos % v != 0:  # one bad position is enough
                beautiful = False
                break
        if beautiful:
            count += 1
    return count
