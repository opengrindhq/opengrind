def shortest_completing_word(license_plate: str, words: list[str]) -> str:
    # Wrong on purpose: checks that each letter appears, not how many times it must appear.
    needed = {ch for ch in license_plate.lower() if "a" <= ch <= "z"}
    best = None
    for word in words:
        if needed <= set(word) and (best is None or len(word) < len(best)):
            best = word
    return best
