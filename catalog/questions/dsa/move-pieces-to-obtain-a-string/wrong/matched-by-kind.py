def can_change(start: str, target: str) -> bool:
    # Wrong on purpose: pairs the k-th L with the k-th L and the k-th R with the k-th R, so pieces may cross.
    for letter in "LR":
        before = [i for i, c in enumerate(start) if c == letter]
        after = [i for i, c in enumerate(target) if c == letter]
        if len(before) != len(after):
            return False
        for i, j in zip(before, after):
            if letter == "L" and j > i:
                return False
            if letter == "R" and j < i:
                return False
    return True
