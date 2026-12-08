def check_inclusion(s1, s2):
    # Wrong on purpose: a block passes if it contains every letter of s1, however many times each one appears.
    size = len(s1)
    wanted = set(s1)
    for start in range(len(s2) - size + 1):
        if wanted <= set(s2[start:start + size]):
            return True
    return False
