def min_extra_char(s, dictionary):
    words = set(dictionary)
    n = len(s)
    fewest = [0]  # fewest[i]: the fewest extra letters in the first i letters of s
    for i in range(1, n + 1):
        leave = fewest[i - 1] + 1  # leave the last letter over
        fewest.append(leave)
        for start in range(i):
            piece = s[start:i]  # or end with a word
            if piece in words:
                take = fewest[start]
                fewest[i] = min(fewest[i], take)
    return fewest[n]
