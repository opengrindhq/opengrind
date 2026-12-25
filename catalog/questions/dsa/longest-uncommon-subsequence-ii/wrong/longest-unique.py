from collections import Counter


def find_longest_uncommon(strs: list[str]) -> int:
    # Wrong on purpose: an entry that appears once may still be made by another entry.
    counts = Counter(strs)
    unique = [s for s in strs if counts[s] == 1]
    return max((len(s) for s in unique), default=-1)
