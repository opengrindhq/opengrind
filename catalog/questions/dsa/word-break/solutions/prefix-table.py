def word_break(s, word_dict):
    words = set(word_dict)
    longest = max(len(word) for word in word_dict)
    can = [False] * (len(s) + 1)
    can[0] = True
    for end in range(1, len(s) + 1):
        for length in range(1, min(longest, end) + 1):
            if can[end - length] and s[end - length:end] in words:
                can[end] = True
                break
    return can[len(s)]
