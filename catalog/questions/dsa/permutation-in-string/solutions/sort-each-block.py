def check_inclusion(s1, s2):
    size = len(s1)
    target = sorted(s1)
    for start in range(len(s2) - size + 1):
        if sorted(s2[start:start + size]) == target:
            return True
    return False
