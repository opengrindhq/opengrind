def num_splits(s: str) -> int:
    # Wrong on purpose: takes the right side's count to be the total minus the left side's, so a letter on both sides is lost.
    total = len(set(s))
    good = 0
    left = set()
    for i in range(len(s) - 1):
        left.add(s[i])
        if len(left) == total - len(left):
            good += 1
    return good
