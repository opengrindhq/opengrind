from itertools import permutations


def count_distinct_permutations(s: str) -> int:
    found = set()
    for order in permutations(range(len(s))):  # an ordering of the positions, so equal letters stay apart
        word = "".join(s[i] for i in order)
        found.add(word)
    return len(found)
