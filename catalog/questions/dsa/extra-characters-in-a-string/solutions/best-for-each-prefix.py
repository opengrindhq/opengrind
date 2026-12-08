def min_extra_char(s, dictionary):
    words = set(dictionary)
    n = len(s)
    # fewest[i] is the fewest extra letters in the first i letters of s.
    fewest = [0] * (n + 1)
    for i in range(1, n + 1):
        fewest[i] = fewest[i - 1] + 1  # leave the last letter over
        for start in range(i):
            if s[start:i] in words:
                fewest[i] = min(fewest[i], fewest[start])
    return fewest[n]
