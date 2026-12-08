def is_circular_sentence(sentence: str) -> bool:
    # Wrong on purpose: check only the spaces and skip the wrap-around link.
    for i, ch in enumerate(sentence):
        if ch == " " and sentence[i - 1] != sentence[i + 1]:
            return False
    return True
