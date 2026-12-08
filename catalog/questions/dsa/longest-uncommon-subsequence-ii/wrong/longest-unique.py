from collections import Counter


def find_longest_uncommon(strs: list[str]) -> int:
    # Wrong on purpose: ignores whether a string sits inside a longer one.
    counts = Counter(strs)
    unique = [s for s in strs if counts[s] == 1]
    return max((len(s) for s in unique), default=-1)
