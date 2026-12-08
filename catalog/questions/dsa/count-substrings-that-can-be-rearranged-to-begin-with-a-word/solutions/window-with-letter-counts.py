def valid_substring_count(word1, word2):
    need = [0] * 26
    for ch in word2:
        need[ord(ch) - 97] += 1
    codes = [ord(ch) - 97 for ch in word1]
    have = [0] * 26
    missing = len(word2)
    n = len(codes)
    total = 0
    right = 0
    for left in range(n):
        while right < n and missing > 0:
            c = codes[right]
            if have[c] < need[c]:
                missing -= 1
            have[c] += 1
            right += 1
        if missing == 0:
            total += n - right + 1
        c = codes[left]
        have[c] -= 1
        if have[c] < need[c]:
            missing += 1
    return total
