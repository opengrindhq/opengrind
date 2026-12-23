def reverse_words(s):
    words = s.split()  # with no argument, a run of spaces is one gap
    words.reverse()
    out = " ".join(words)
    return out
