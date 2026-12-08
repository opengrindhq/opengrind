def check_inclusion(s1, s2):
    # Wrong on purpose: the range stops one block early, so a match at the very end is missed.
    size = len(s1)
    target = sorted(s1)
    for start in range(len(s2) - size):
        if sorted(s2[start:start + size]) == target:
            return True
    return False
