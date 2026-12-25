def num_splits(s: str) -> int:
    n = len(s)
    good = 0
    for i in range(1, n):
        # The cut before position i leaves s[:i] on the left and s[i:] on the right.
        left = set(s[:i])
        right = set(s[i:])
        if len(left) == len(right):
            good += 1
    return good
