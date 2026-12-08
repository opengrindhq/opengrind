def reverse_words(s: list[str]) -> None:
    # Not in place: the words are copied out, reversed, and copied back.
    words = "".join(s).split(" ")
    words.reverse()
    s[:] = list(" ".join(words))
