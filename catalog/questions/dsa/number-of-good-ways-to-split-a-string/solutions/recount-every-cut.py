def num_splits(s: str) -> int:
    good = 0
    for i in range(1, len(s)):
        if len(set(s[:i])) == len(set(s[i:])):
            good += 1
    return good
