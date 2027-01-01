def valid_substring_count(word1, word2):
    need = dict.fromkeys("abcdefghijklmnopqrstuvwxyz", 0)
    for ch in word2:
        need[ch] += 1
    n = len(word1)
    total = 0
    for start in range(n):
        have = dict.fromkeys(need, 0)  # the letters of word1[start..end]
        missing = len(word2)
        found = 0
        for end in range(start, n):
            ch = word1[end]
            if have[ch] < need[ch]:
                missing -= 1
            have[ch] += 1
            if missing == 0:
                found += 1
        total += found
    return total
