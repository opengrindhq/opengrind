def check_if_pangram(sentence: str) -> bool:
    # Wrong on purpose: any sentence of 26 letters or more is taken as a pangram.
    return len(sentence) >= 26
