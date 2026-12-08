def check_inclusion(s1, s2):
    size = len(s1)
    if size > len(s2):
        return False
    need = [0] * 26
    have = [0] * 26
    for ch in s1:
        need[ord(ch) - ord("a")] += 1
    for i, ch in enumerate(s2):
        have[ord(ch) - ord("a")] += 1
        if i >= size:
            have[ord(s2[i - size]) - ord("a")] -= 1
        if i >= size - 1 and have == need:
            return True
    return False
