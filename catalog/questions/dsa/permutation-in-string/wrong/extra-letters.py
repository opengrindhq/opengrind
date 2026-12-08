def check_inclusion(s1, s2):
    # Wrong on purpose: the count is never limited to the length of s1, so extra letters are allowed.
    need = [0] * 26
    have = [0] * 26
    for ch in s1:
        need[ord(ch) - ord("a")] += 1
    for ch in s2:
        have[ord(ch) - ord("a")] += 1
        if all(have[i] >= need[i] for i in range(26)):
            return True
    return False
