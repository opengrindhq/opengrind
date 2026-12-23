def min_window_subsequence(s1, s2):
    n, m = len(s1), len(s2)
    shortest = begin = -1  # length and start of the best piece, or -1 if none yet
    for start in range(n):
        if s1[start] != s2[0]:
            continue
        j = 0  # how many letters of s2 are matched
        for k in range(start, n):
            if s1[k] == s2[j]:
                j += 1
                if j == m:
                    length = k - start + 1
                    # Starts only move right, so on a tie the piece we have is the leftmost.
                    if shortest < 0 or length < shortest:
                        shortest, begin = length, start
                    break
    if shortest < 0:
        return ""
    return s1[begin:begin + shortest]
