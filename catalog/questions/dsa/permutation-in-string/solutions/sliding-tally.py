def check_inclusion(s1, s2):
    size = len(s1)
    if size > len(s2):
        return False
    need = [0] * 26  # how many of each letter s1 has
    have = [0] * 26  # how many of each letter the block has
    for ch in s1:
        need[ord(ch) - ord("a")] += 1
    for end in range(len(s2)):
        start = max(0, end - size + 1)
        length = end - start + 1  # shorter than size until the first block is full
        entering = ord(s2[end]) - ord("a")
        have[entering] += 1
        if end >= size:
            leaving = ord(s2[end - size]) - ord("a")
            have[leaving] -= 1
        if length == size and have == need:
            return True
    return False
