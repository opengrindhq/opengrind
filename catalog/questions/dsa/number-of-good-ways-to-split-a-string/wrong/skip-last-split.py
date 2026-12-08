def num_splits(s: str) -> int:
    # Wrong on purpose: only tries the cuts that leave at least two letters on the right.
    good = 0
    for i in range(1, len(s) - 1):
        if len(set(s[:i])) == len(set(s[i:])):
            good += 1
    return good
