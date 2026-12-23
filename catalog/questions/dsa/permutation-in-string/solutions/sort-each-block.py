def check_inclusion(s1, s2):
    size = len(s1)
    target = sorted(s1)
    for start in range(len(s2) - size + 1):
        block = sorted(s2[start:start + size])
        if block == target:
            return True
    return False
