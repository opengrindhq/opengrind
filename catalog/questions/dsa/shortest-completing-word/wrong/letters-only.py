def shortest_completing_word(license_plate: str, words: list[str]) -> str:
    # Wrong on purpose: checks that each letter appears, not how many times it must appear.
    needed = set(license_plate.lower()) & set("abcdefghijklmnopqrstuvwxyz")
    best = None
    for word in words:
        present = needed <= set(word)
        if present and (best is None or len(word) < len(best)):
            best = word
    return best
