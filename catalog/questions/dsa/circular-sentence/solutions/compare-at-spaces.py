def is_circular_sentence(sentence: str) -> bool:
    # The wrap-around link between the last and first letters is not beside a space.
    if sentence[0] != sentence[-1]:
        return False
    # The sentence has no leading or trailing spaces, so every space has a letter on each side.
    for i, ch in enumerate(sentence):
        if ch == " " and sentence[i - 1] != sentence[i + 1]:
            return False
    return True
