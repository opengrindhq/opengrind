from itertools import permutations


def get_permutation(n: int, k: int) -> str:
    everything = ["".join(map(str, p)) for p in permutations(range(1, n + 1))]
    return everything[k - 1]
