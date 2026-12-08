def word_break(s, word_dict):
    # Wrong on purpose: always takes the longest word that matches here, and never goes back.
    words = sorted(word_dict, key=len, reverse=True)
    start = 0
    while start < len(s):
        for word in words:
            if s.startswith(word, start):
                start += len(word)
                break
        else:
            return False
    return True
