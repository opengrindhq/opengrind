def arrange_words(text: str) -> str:
    words = text.split()
    # Wrong on purpose: sorts the words as they are, so a moved capital letter stays where it moved.
    ordered = sorted(words, key=len)
    placed = []
    for word in ordered:
        placed.append(word)
    sentence = " ".join(placed)
    result = sentence[0].upper() + sentence[1:]
    return result
