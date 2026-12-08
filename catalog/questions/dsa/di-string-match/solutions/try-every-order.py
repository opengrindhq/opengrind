from itertools import permutations


def di_string_match(s: str) -> list[int]:
    n = len(s)
    for perm in permutations(range(n + 1)):
        if all((perm[i] < perm[i + 1]) == (s[i] == "I") for i in range(n)):
            return list(perm)
    return []
