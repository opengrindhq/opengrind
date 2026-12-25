def is_circular_sentence(sentence: str) -> bool:
    # Wrong on purpose: turns every letter lowercase before comparing.
    lowered = sentence.lower()
    last, first = lowered[-1], lowered[0]
    if last != first:
        return False
    for i, ch in enumerate(lowered):
        if ch == " ":
            before, after = lowered[i - 1], lowered[i + 1]
            if before != after:
                return False
    return True
