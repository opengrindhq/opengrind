from itertools import permutations


def k_inverse_pairs(n: int, k: int) -> int:
    count = 0
    for arrangement in permutations(range(1, n + 1)):
        pairs = 0
        for i in range(n):
            for j in range(i + 1, n):
                if arrangement[i] > arrangement[j]:
                    pairs += 1
        if pairs == k:
            count += 1
    return count % (10**9 + 7)
