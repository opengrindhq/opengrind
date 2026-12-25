def is_circular_sentence(sentence: str) -> bool:
    # The wrap link joins the last word back to the first. No space marks it.
    last, first = sentence[-1], sentence[0]
    if last != first:
        return False
    # Every other link is at a space. The sentence never starts or ends with one, so both neighbours are letters.
    for i, ch in enumerate(sentence):
        if ch == " ":
            before, after = sentence[i - 1], sentence[i + 1]
            if before != after:
                return False
    return True
