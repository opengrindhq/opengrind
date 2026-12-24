def reverse_words(s: list[str]) -> None:
    # Not in place: the words are copied out, reversed, and copied back.
    words = "".join(s).split(" ")
    words.reverse()
    end = 0
    for word in words:
        if end > 0:
            s[end] = " "
            end += 1
        for letter in word:
            s[end] = letter
            end += 1
