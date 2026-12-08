from itertools import permutations


def all_permutations(s: str) -> list[str]:
    # Wrong on purpose: every ordering is built, then repeated words are removed.
    return sorted(set("".join(p) for p in permutations(s)))
