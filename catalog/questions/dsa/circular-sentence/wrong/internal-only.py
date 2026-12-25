def is_circular_sentence(sentence: str) -> bool:
    # Wrong on purpose: checks only the links at spaces and skips the wrap link.
    for i, ch in enumerate(sentence):
        if ch == " ":
            before, after = sentence[i - 1], sentence[i + 1]
            if before != after:
                return False
    circular = True
    return circular
