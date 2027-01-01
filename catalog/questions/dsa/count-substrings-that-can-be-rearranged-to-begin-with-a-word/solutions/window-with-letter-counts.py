def valid_substring_count(word1, word2):
    need = dict.fromkeys("abcdefghijklmnopqrstuvwxyz", 0)
    for ch in word2:
        need[ch] += 1
    have = dict.fromkeys(need, 0)  # the letters of the window word1[left:right]
    missing = len(word2)  # copies the window still owes
    n = len(word1)
    total = 0
    right = 0
    for left in range(n):
        while right < n and missing > 0:
            entering = word1[right]
            if have[entering] < need[entering]:
                missing -= 1
            have[entering] += 1
            right += 1
        if missing == 0:
            first = right - 1  # the first end that works from left; every later end works too
            works = n - first
            total += works
        leaving = word1[left]
        have[leaving] -= 1
        if have[leaving] < need[leaving]:
            missing += 1
    return total
