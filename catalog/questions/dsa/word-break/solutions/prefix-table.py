def word_break(s, word_dict):
    words = set(word_dict)
    longest = max(len(word) for word in word_dict)  # no piece longer than this can be a word
    can = [False] * (len(s) + 1)  # can[i]: the first i letters can be cut into words
    can[0] = True  # no letters at all need no cut
    for end in range(1, len(s) + 1):
        for length in range(1, min(longest, end) + 1):
            start = end - length  # the last piece is s[start:end]
            piece = s[start:end]
            if can[start] and piece in words:
                can[end] = True
                break
    return can[len(s)]
