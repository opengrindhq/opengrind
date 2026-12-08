def arrange_words(text: str) -> str:
    # Wrong on purpose: sorts the words as they are, so a moved capital letter stays where it moved.
    ordered = sorted(text.split(), key=len)
    result = " ".join(ordered)
    return result[0].upper() + result[1:]
