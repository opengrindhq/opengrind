from itertools import permutations


def di_string_match(s: str) -> list[int]:
    n = len(s)
    for perm in permutations(range(n + 1)):
        i = 0  # the first letter this order breaks
        while i < n and (perm[i] < perm[i + 1]) == (s[i] == "I"):
            i += 1
        if i == n:
            return list(perm)
    return []
