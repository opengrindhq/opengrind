from itertools import permutations


def count_distinct_permutations(s: str) -> int:
    return len(set(permutations(s)))
